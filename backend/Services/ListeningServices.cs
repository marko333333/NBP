////https://github.com/seredis/StackExchange.Redis/blob/main/docs/Streams.md StreamEntry - Each stream entry contains a unique ID and an array of name/value pairs

using Neo4jClient;
using Microsoft.Extensions.Logging;
public class ListeningServices
{
    private readonly IDatabase _db;
    private readonly SongService _songs;
    private readonly IGraphClient _graphClient;
    private readonly ILogger<ListeningServices> _logger;

    public ListeningServices(IDatabase db, SongService songs,IGraphClient graphClient,ILogger<ListeningServices> logger)
    {
        _db = db;
        _songs = songs;
        _graphClient = graphClient;
        _logger = logger;
    }
//  TODO: smisli bolju logiku kako da se pamti koliko je puta neko poslusao pesmu
    public async Task<ListenEvent?> RecordAsync(long userId, long songId)
    {
        //provere   
        if(!await _db.KeyExistsAsync(RedisKeys.User(userId))) return null;
        
        var song = await  _songs.GetAsync(songId);
        if(song is null) return null;
        //novi entry
        var listenedAt = DateTime.UtcNow;
        var entry = new NameValueEntry[]
        {
            new("userId", userId),
            new("songId", songId),
            new("artistId", song.ArtistId),
            new("listenedAt", listenedAt.ToString("O"))
        };
        //transakcija
        var tran = _db.CreateTransaction();
        var streamIdTask = tran.StreamAddAsync(RedisKeys.Listens, entry);
        _ = tran.StreamAddAsync(RedisKeys.UserListens(userId), entry);

        // brojaci: svako slušanje povecava skor za 1
        _ = tran.SortedSetIncrementAsync(RedisKeys.TopSongs(userId), songId, 1);
        _ = tran.SortedSetIncrementAsync(RedisKeys.TopArtists(userId), song.ArtistId, 1);
        _ = tran.SortedSetIncrementAsync(RedisKeys.LeaderboardSongs, songId, 1);
        _ = tran.SortedSetIncrementAsync(RedisKeys.LeaderboardArtists, song.ArtistId, 1);

        if (!await tran.ExecuteAsync()) return null;

        //povezivanje korisnika i pesme u Neo4j grafu
        try
        {
            await _graphClient.Cypher
                .Merge("(user:User {userId: $userId})")
                .WithParam("userId", userId)
                .Merge("(song:Song {songId: $songId})")
                .WithParam("songId", songId)
                .With("user, song")
                .Merge("(user)-[:LISTENED_TO]->(song)")
                .ExecuteWithoutResultsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Neuspesno povezivanje korisnika {UserId} i pesme {SongId} u Neo4j",userId,songId);
        }

        return new ListenEvent
        {
            Id = (await streamIdTask).ToString(),
            UserId = userId,
            SongId = songId,
            ArtistId = song.ArtistId,
            ListenedAt = listenedAt
        };
    }

    public async Task<List<ListenEvent>> GetHistoryAsync(long userId, int count = 20)
    {
        var entries = await _db.StreamRangeAsync(RedisKeys.UserListens(userId), count: count, messageOrder: Order.Descending);
        return entries.Select(ToEvent).ToList();
    }
    private static ListenEvent ToEvent(StreamEntry entry)
    {
        var d = entry.Values.ToDictionary(x => (string)x.Name!, x => (string)x.Value!);

        return new ListenEvent
        {
            Id = entry.Id.ToString(),
            UserId = long.Parse(d["userId"]),
            SongId = long.Parse(d["songId"]),
            ArtistId = long.Parse(d["artistId"]),
            ListenedAt = DateTime.Parse(d["listenedAt"], null, DateTimeStyles.RoundtripKind)
        };
    }

    public async Task<Dictionary<long, int>> GetDistinctSongsPerArtistAsync(long userId)
    {
        var entries = await _db.StreamRangeAsync(
            RedisKeys.UserListens(userId));

        var songIds = entries
            .Select(entry =>
            {
                var value = entry.Values
                    .FirstOrDefault(x => x.Name == "songId").Value;

                return long.TryParse(value.ToString(), out var id)
                    ? id
                    : (long?)null;
            })
            .Where(id => id.HasValue)
            .Select(id => id.Value)
            .Distinct();

        var result = new Dictionary<long, int>();

        foreach (var songId in songIds)
        {
            var song = await _songs.GetAsync(songId);

            if (song is null)
                continue;

            if (!result.ContainsKey(song.ArtistId))
                result[song.ArtistId] = 0;

            result[song.ArtistId]++;
        }

        return result;
    }

}