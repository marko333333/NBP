public class PlaylistService
{
    private readonly IDatabase _db;
    private readonly SongService _songs;

    public PlaylistService(IDatabase db, SongService songs)
    {
        _db = db;
        _songs = songs;
    }
    //converters
    private static HashEntry[] ToHash(Playlist p) => new HashEntry[]
    {
        new("id", p.Id),
        new("name", p.Name),
        new("ownerId", p.OwnerId),
        new("createdAt", p.CreatedAt.ToString("O"))//round-trip data/time pattern"2026-12-03T17:30:00.0000000"
    };

    private static Playlist? FromHash(HashEntry[] h)
    {
        if (h.Length == 0) return null;
        var d = h.ToDictionary(e => (string)e.Name!, e => (string)e.Value!);
        return new Playlist
        {
            Id = long.Parse(d["id"]),
            Name = d["name"],
            OwnerId = long.Parse(d["ownerId"]),
            CreatedAt = DateTime.Parse(d["createdAt"], null, DateTimeStyles.RoundtripKind)
        };
    }

    public async Task<Playlist?> CreateAsync(long ownerId, string name)
    {
        if (!await _db.KeyExistsAsync(RedisKeys.User(ownerId))) return null;

        var id = await _db.StringIncrementAsync(RedisKeys.NextId("playlist"));
        var playlist = new Playlist
        {
          Id = id,
          Name = name,
          OwnerId = ownerId  
        };

        await _db.HashSetAsync(RedisKeys.Playlist(id), ToHash(playlist));
        await _db.SetAddAsync(RedisKeys.UserPlaylists(ownerId), id);
        return playlist;
    }

    public async Task<Playlist?> GetAsync(long id)
    {
        return FromHash(await _db.HashGetAllAsync(RedisKeys.Playlist(id)));
    }
    public async Task<List<Playlist>> GetByUserPlaylistAsync(long userId)
    {
        var ids = await _db.SetMembersAsync(RedisKeys.UserPlaylists(userId));
        var result = new List<Playlist>();
        foreach(var id in ids)
        {
            var p = await GetAsync((long)id);
            if(p is not null) result.Add(p);
        }
        return result;
    }

    public async Task<bool> RenameAsync(long id, string name)
    {
        if(!await _db.KeyExistsAsync(RedisKeys.Playlist(id))) return false;
        await _db.HashSetAsync(RedisKeys.Playlist(id), "name", name);
        return true;
    }

    public async Task<bool> AddSongAsync(long playlistId, long songId)
    {
        if(!await _db.KeyExistsAsync(RedisKeys.Playlist(playlistId))) return false;
        if(!await _db.KeyExistsAsync(RedisKeys.Song(songId))) return false;
        await _db.ListRightPushAsync(RedisKeys.PlaylistSongs(playlistId), songId);//dodavanje na tail
        return true;
    }

    public async Task<bool> RemoveSongAsync(long playlistId, long songId)
    {
        // count = 1: uklanja samo prvo pojavljivanje pesme
        var removed = await _db.ListRemoveAsync(
            RedisKeys.PlaylistSongs(playlistId), songId, 1);

        if (removed == 0)
            return false;   // pesma nije bila u playlisti (ili playlista ne postoji)

        // Redis sam briše praznu listu, pa je dužina 0 kad nema više pesama
        var remaining = await _db.ListLengthAsync(RedisKeys.PlaylistSongs(playlistId));
        if (remaining == 0)
            await DeleteAsync(playlistId);

        return true;
    }

    public async Task<List<Song>> GetSongsAsync(long playlistId)
    {
        var ids = await _db.ListRangeAsync(RedisKeys.PlaylistSongs(playlistId));
        var result = new List<Song>();
        foreach(var id in ids)
        {
            var s = await _songs.GetAsync((long)id);
            if(s is not null) result.Add(s);
        }
        return result;
    }
    public async Task<bool> DeleteAsync(long id)
    {
        var playlist = await GetAsync(id);
        if(playlist is null) return false;
        await _db.SetRemoveAsync(RedisKeys.UserPlaylists(playlist.OwnerId), id);
        await _db.KeyDeleteAsync(RedisKeys.PlaylistSongs(id));
        return await _db.KeyDeleteAsync(RedisKeys.Playlist(id));
    }
}