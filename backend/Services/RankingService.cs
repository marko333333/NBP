
public class RankingService
{
    private readonly IDatabase _db;
    private readonly SongService _songs;
    private readonly ArtistService _artists;

    public RankingService(IDatabase db, SongService songs, ArtistService artists)
    {
        _db = db;
        _songs = songs;
        _artists = artists;
    }

    public async Task<List<RankedSong>> GetTopSongsAsync(string key, int count)
    {
        var entries = await _db.SortedSetRangeByRankWithScoresAsync(key, 0, count - 1, Order.Descending);
        var result = new List<RankedSong>();
        foreach(var entry in entries)
        {
            var song = await _songs.GetAsync((long)entry.Element);
            if(song is null) continue;//ako je pesma u medjuvremenu obrisana preskoci
            result.Add(new RankedSong(result.Count + 1, song, (long)entry.Score));
        }
        return result;
    }

    public async Task<List<RankedArtist>> GetTopArtistsAsync(string key, int count)
    {
        var entries = await _db.SortedSetRangeByRankWithScoresAsync(key, 0, count - 1, Order.Descending);
        var result = new List<RankedArtist>();
        foreach(var entry in entries)
        {
            var artist = await _artists.GetAsync((long)entry.Element);
            if(artist is null) continue;
            result.Add(new RankedArtist(result.Count + 1, artist, (long)entry.Score));
        }
        return result;
    }
}