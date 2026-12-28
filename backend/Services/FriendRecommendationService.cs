using Neo4jClient;
using Neo4jClient.Cypher;

public class FriendRecommendationService
{
    //tezine score-a
    private const int MutualFriendWeight = 3;
    private const int SharedArtistWeight = 2;
    private const int SharedSongWeight = 1;

    private readonly IGraphClient _graphClient;
    private const string CandidateFilter =
        "candidate.userId <> $userId" + " AND NOT (user)-[:FRIENDS_WITH|SENT_REQUEST]-(candidate)";

    public FriendRecommendationService(IGraphClient graphClient)
    {
        _graphClient = graphClient;
    }

    //za svakog kandidata vraca id-jeve cvorova (prijatelja ili izvodjaca) koji ga povezuju sa korisnikom
    private async Task<Dictionary<long,List<long>>> GetConnectionsAsync(long userId,string pattern,string idProperty)
    {
        var result = await _graphClient.Cypher
            .Match(pattern)
            .WithParam("userId",userId)
            .Where(CandidateFilter)
            .With("candidate, collect(DISTINCT " + idProperty + ") AS ids")
            .Return(() => new
            {
                CandidateId = Return.As<long>("candidate.userId"),
                Ids = Return.As<IEnumerable<long>>("ids")
            })
            .ResultsAsync;

        return result.ToDictionary(x => x.CandidateId,x => x.Ids.OrderBy(id => id).ToList());
    }

    //za svakog kandidata vraca samo broj razlicitih cvorova koji ga povezuju sa korisnikom
    private async Task<Dictionary<long,int>> GetCountsAsync(long userId,string pattern,string countedNode)
    {
        var result = await _graphClient.Cypher
            .Match(pattern)
            .WithParam("userId",userId)
            .Where(CandidateFilter)
            .With("candidate, count(DISTINCT " + countedNode + ") AS total")
            .Return(() => new
            {
                CandidateId = Return.As<long>("candidate.userId"),
                Total = Return.As<int>("total")
            })
            .ResultsAsync;

        return result.ToDictionary(x => x.CandidateId,x => x.Total);
    }
    private static FriendRecommendation CreateRecommendation(long candidateId,Dictionary<long,List<long>> mutualFriends,Dictionary<long,List<long>> sharedArtists,Dictionary<long,int> sharedSongs)
    {
        var mutualIds = mutualFriends.GetValueOrDefault(candidateId) ?? new List<long>();
        var artistIds = sharedArtists.GetValueOrDefault(candidateId) ?? new List<long>();
        var songs = sharedSongs.GetValueOrDefault(candidateId);

        return new FriendRecommendation
        {
            Id = candidateId,
            MutualFriendsCount = mutualIds.Count,
            MutualFriendIds = mutualIds,
            SharedArtistsCount = artistIds.Count,
            SharedArtistIds = artistIds,
            SharedSongs = songs,
            Score = mutualIds.Count * MutualFriendWeight + artistIds.Count * SharedArtistWeight + songs * SharedSongWeight
        };
    }
     public async Task<List<FriendRecommendation>> GetRecommendationsAsync(long userId,int limit = 10)
    {
        var mutualFriends = await GetConnectionsAsync(userId,
            "(user:User {userId: $userId})-[:FRIENDS_WITH]-(friend:User)-[:FRIENDS_WITH]-(candidate:User)",
            "friend.userId");

        var sharedArtists = await GetConnectionsAsync(userId,
            "(user:User {userId: $userId})-[:LISTENED_TO]->(:Song)-[:BY]->(artist:Artist)<-[:BY]-(:Song)<-[:LISTENED_TO]-(candidate:User)",
            "artist.artistId");

        var sharedSongs = await GetCountsAsync(userId,
            "(user:User {userId: $userId})-[:LISTENED_TO]->(song:Song)<-[:LISTENED_TO]-(candidate:User)",
            "song");

        //spajamo sva tri signala po id-u kandidata
        var candidateIds = mutualFriends.Keys
            .Union(sharedArtists.Keys)
            .Union(sharedSongs.Keys);

        return candidateIds
            .Select(id => CreateRecommendation(id,mutualFriends,sharedArtists,sharedSongs))
            .OrderByDescending(recommendation => recommendation.Score)
            .ThenBy(recommendation => recommendation.Id)
            .Take(limit)
            .ToList();
    }
    
}