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
    //za svakog kandidata vraca razlicit broj cvorova(prijatelji, pesme, izvodjaci)
    public async Task <Dictionary<long,int>> GetCountsAsync(long userId, string pattern, string countedNode)
    {
        var result = await _graphClient.Cypher
        .Match(pattern)
        .WithParam("userId", userId)
        .Where(CandidateFilter)
        .With("candidate, count(DISTINCT " + countedNode + ") AS total")
        .Return( () => new
        {
            CandidateId = Return.As<long>("candidate.userId"),
            Total = Return.As<int>("total")
        }).ResultsAsync;

        return result.ToDictionary(x=>x.CandidateId, x => x.Total);
    }
    private static FriendRecommendationResponse CreateRecommendation(long candidateId, Dictionary<long, int> mutualFriends, Dictionary<long,int> sharedArtist, Dictionary<long,int> sharedSongs)
    {
        var mutual = mutualFriends.GetValueOrDefault(candidateId);
        var artists = sharedArtist.GetValueOrDefault(candidateId);
        var songs = sharedSongs.GetValueOrDefault(candidateId);

        var reasons = new List<string>();
        if(mutual > 0)
            reasons.Add($"Zajednicki prijatelji : {mutual}");
        if(artists > 0)
            reasons.Add($"Zajednicki izvodjaci : {artists}");
        if(songs > 0)
            reasons.Add($"Zajednicke pesme: {songs}");
        
        return new FriendRecommendationResponse
        {
            Id = candidateId,
            MutualFriends = mutual,
            SharedArtists = artists,
            SharedSongs = songs,
            Score = mutual * MutualFriendWeight + artists * SharedArtistWeight + songs * SharedSongWeight,
            Reason = string.Join(", ", reasons)
        };
    }
    public async Task<List<FriendRecommendationResponse>> GetRecommendationsnAsync(long userId, int limit = 10)
    {
        var mutualFriends = await GetCountsAsync(userId,
        "(user:User {userId: $userId})-[:FRIENDS_WITH]-(friend:User)-[:FRIENDS_WITH]-(candidate:User)","friend");
        var sharedArtist = await GetCountsAsync(userId,
        "(user:User {userId: $userId})-[:LISTENED_TO]->(:Song)-[:BY]->(artist:Artist)<-[:BY]-(:Song)<-[:LISTENED_TO]-(candidate:User)","artist");
        var sharedSongs = await GetCountsAsync(userId,
        "(user:User {userId: $userId})-[:LISTENED_TO]->(song:Song)<-[:LISTENED_TO]-(candidate:User)","song");
        //spajamo sve id-jeve
        var candidateIds = mutualFriends.Keys.Union(sharedArtist.Keys).Union(sharedSongs.Keys);

        return candidateIds
        .Select(id => CreateRecommendation(id, mutualFriends, sharedArtist, sharedSongs))
        .OrderByDescending(recc => recc.Score)
        .ThenBy(recc => recc.Id)
        .Take(limit)
        .ToList();
    }
    
}