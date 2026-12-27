using Neo4jClient;
using Neo4jClient.Cypher;
public class SongRecommendationService
{
    private readonly IGraphClient _graphClient;

    public SongRecommendationService(IGraphClient graphClient)
    {
        _graphClient = graphClient;
    }

    public async Task<List<long>> GetRecommendedSongIdsAsync(long userId, int limit = 10)
    {
        var result = await _graphClient.Cypher
            .Match("(user:User {userId: $userId})-[:FRIENDS_WITH]-(friend:User)-[:LISTENED_TO]->(song:Song)")
            .WithParam("userId", userId)
            .Where("NOT (user)-[:LISTENED_TO]->(song)")
            .With("song, count(DISTINCT friend) AS friendCount")
            .Return(() => new
            {
                SongId = Return.As<long>("song.songId"),
                FriendCount = Return.As<int>("friendCount")
            })
            .OrderBy("friendCount DESC")
            .Limit(limit)
            .ResultsAsync;

        return result.Select(x => x.SongId).ToList();
    }
}