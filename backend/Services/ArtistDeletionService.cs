public class ArtistDeletionService
{
    private readonly IDatabase _db;
    private readonly ArtistService _artists;
    private readonly SongService _songs;
    private readonly GraphSyncService _graph;

    public ArtistDeletionService(IDatabase db,ArtistService artists,SongService songs, GraphSyncService graph)
    {
        _db = db;
        _artists = artists;
        _songs = songs;
        _graph = graph;
    }

    private async Task<List<Song>> GetArtistSongsAsync(long artistId)
    {
        var allSongs = await _songs.GetAllAsync();

        return allSongs
            .Where(song => song.ArtistId == artistId)
            .ToList();
    }

    private async Task RemoveSongsFromPlaylistsAsync(List<Song> songs)
    {
        var users = await _db.SetMembersAsync(RedisKeys.Users);

        foreach (var userId in users)
        {
            var playlistIds = await _db.SetMembersAsync(
                RedisKeys.UserPlaylists((long)userId));

            foreach (var playlistId in playlistIds)
            {
                long id = (long)playlistId;

                foreach (var song in songs)
                {   
                    //nula oznacava uklanjanje sva pojavljivanja elementa, a ne samo jedno
                    await _db.ListRemoveAsync(RedisKeys.PlaylistSongs(id),song.Id,0);
                }
            }
        }
    }

    private async Task RemoveSongsFromHistoryAsync(List<Song> songs)
    {
        var songIds = songs
            .Select(song => song.Id.ToString())
            .ToHashSet();

        var users = await _db.SetMembersAsync(RedisKeys.Users);

        await RemoveFromStreamAsync(RedisKeys.Listens, songIds);

        foreach (var userId in users)
        {
            await RemoveFromStreamAsync(RedisKeys.UserListens((long)userId),songIds);
        }
    }

    private async Task RemoveFromStreamAsync(RedisKey streamKey,HashSet<string> songIds)
    {
        var entries = await _db.StreamRangeAsync(streamKey);

        foreach (var entry in entries)
        {
            var songIdEntry = entry.Values
            .FirstOrDefault(value => value.Name == "songId");

        if (string.IsNullOrEmpty(songIdEntry.Name.ToString()))
                continue;

        var songId = songIdEntry.Value.ToString();

            if (songIds.Contains(songId))
            {
                await _db.StreamDeleteAsync(streamKey,new RedisValue[] { entry.Id });
            }
        }
    }

    private async Task RemoveSongsFromRankingsAsync(long artistId,List<Song> songs)
    {
        var users = await _db.SetMembersAsync(RedisKeys.Users);

        //uklanjamo pesme iz globalnog rangiranja
        foreach (var song in songs)
        {
            await _db.SortedSetRemoveAsync(
                RedisKeys.LeaderboardSongs,
                song.Id);
        }

        //uklanjamo izvodjaca iz globalnog rangiranja
        await _db.SortedSetRemoveAsync(
            RedisKeys.LeaderboardArtists,
            artistId);

        //uklanjamo pesme i izvodjaca iz rangiranja svakog korisnika
        foreach (var userId in users)
        {
            long id = (long)userId;

            foreach (var song in songs)
            {
                await _db.SortedSetRemoveAsync(RedisKeys.TopSongs(id),song.Id);
            }

            await _db.SortedSetRemoveAsync(RedisKeys.TopArtists(id),artistId);
        }
    }

    public async Task<bool> DeleteAsync(long artistId)
    {
        //proveravamo da li izvodjac postoji
        var artist = await _artists.GetAsync(artistId);

        if (artist is null)
            return false;

        //pronalazimo sve pesme izvodjaca
        var songs = await GetArtistSongsAsync(artistId);

        //uklanjamo pesme iz svih plejlista
        await RemoveSongsFromPlaylistsAsync(songs);

        //uklanjamo zapise iz istorije slusanja
        await RemoveSongsFromHistoryAsync(songs);

        //uklanjamo pesme i izvodjaca iz rangiranja
        await RemoveSongsFromRankingsAsync(artistId, songs);

        //brisemo sve pesme izvodjaca
        foreach (var song in songs)
        {
            await _songs.DeleteAsync(song.Id);
        }

        var deleted = await _artists.DeleteAsync(artistId);
        if(deleted)
            await _graph.DeleteArtistAsync(artistId);

        //na kraju brisemo izvodjaca
        return deleted;
    }
}