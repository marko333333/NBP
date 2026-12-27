public class SongService
{
    private readonly IDatabase _db;
    private readonly ArtistService _artists;//nije jos dodato
    private readonly IDeezerService _deezer;
    private readonly GraphSyncService _graph;
     public SongService(IDatabase db, ArtistService artists, IDeezerService deezer, GraphSyncService graph)
    {
        _db = db;
        _artists = artists;
        _deezer = deezer;
        _graph = graph;
    }

    private static HashEntry[] ToHash(Song s) => new HashEntry[]//konverter iz c# objekta u redis hash formata
    {
        new("id", s.Id),
        new("title", s.Title),
        new("artistId", s.ArtistId),
        new("album", s.Album),
        new("coverUrl", s.CoverUrl),
        new("deezerId", s.DeezerId?.ToString() ?? "")
    };

    private static Song? FromHash(HashEntry[] h)//hash redis->c# objekat
    {
        if (h.Length == 0) return null;
        var d = h.ToDictionary(e => (string)e.Name!, e => (string)e.Value!);
        return new Song
        {
            Id = long.Parse(d["id"]),
            Title = d["title"],
            ArtistId = long.Parse(d["artistId"]),
            Album = d["album"],
            CoverUrl = d["coverUrl"],
            DeezerId = d["deezerId"] == "" ? null : long.Parse(d["deezerId"])
        };
    }

    public async Task<Song?> ImportAsync(long deezerId)
    {
        var existing = await GetByDeezerIdAsync(deezerId);
        if (existing is not null)
            return existing;

        var track = await _deezer.GetTrackAsync(deezerId);
        if (track is null)
            return null;

        var artist = await _artists.CreateAsync(track.ArtistName, track.DeezerArtistId);
        if (artist is null)
            return null;

        return await CreateAsync(
        track.Title, artist.Id, track.Album, track.CoverUrl, track.DeezerId);
    }

    public async Task<Song?> GetByDeezerIdAsync(long deezerId)
    {
        var id = await _db.StringGetAsync(RedisKeys.SongByDeezerId(deezerId));
        return id.HasValue ? await GetAsync((long)id) : null;
    }
    public async Task<Song?> CreateAsync(string title, long artistId, string album, string coverUrl, long? deezerId)
    {
        if (!await _db.KeyExistsAsync(RedisKeys.Artist(artistId)))
            return null;

        if (deezerId.HasValue)
        {
            var existing = await GetByDeezerIdAsync(deezerId.Value);
            if (existing is not null)
                return existing;
        }

        var id = await _db.StringIncrementAsync(RedisKeys.NextId("song"));
        var song = new Song
        {
            Id = id,
            Title = title,
            ArtistId = artistId,
            Album = album,
            CoverUrl = coverUrl,
            DeezerId = deezerId
        };

        await _db.HashSetAsync(RedisKeys.Song(id), ToHash(song));
        await _db.SetAddAsync(RedisKeys.Songs, id);

        if (deezerId.HasValue)
            await _db.StringSetAsync(RedisKeys.SongByDeezerId(deezerId.Value), id);

        return song;
    }
    public async Task<Song?> GetAsync(long id)
    {
        return FromHash(await _db.HashGetAllAsync(RedisKeys.Song(id)));
    }
    public async Task<List<Song>> GetAllAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.Songs);
        var result = new List<Song>();
        foreach(var id in ids)
        {
            var s = await GetAsync((long)id);
            if(s is not null) result.Add(s);
        }
        return result;
    }
    
    public async Task<bool> DeleteAsync(long id)
    {
         var song = await GetAsync(id);

        if (song is null)
            return false;

        //brisemo deezer indeks ako pesma ima deezer ID
        if (song.DeezerId.HasValue)
        {
            await _db.KeyDeleteAsync(RedisKeys.SongByDeezerId(song.DeezerId.Value));
        }

        //brisemo ID pesme iz skupa svih pesama
        await _db.SetRemoveAsync(RedisKeys.Songs, id);

        //brisemo hash pesme
        await _db.KeyDeleteAsync(RedisKeys.Song(id));

        await _graph.DeleteSongAsync(id);//sinhronizacija sa neo4j

        return true;
    }
}