using Neo4jClient;
using Microsoft.Extensions.Logging;

public class GraphSyncService
{
    private readonly IServiceProvider _services;
    private readonly ILogger _logger;

    public GraphSyncService(IServiceProvider services, ILogger<GraphSyncService> logger)
    {
        _services = services;
        _logger = logger;
    }

    private async Task RunAsync(Func<IGraphClient,Task> operation, string errorMessage, params object[] args)
    {
        try
        {
            var graph = _services.GetRequiredService<IGraphClient>();
            await operation(graph);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, errorMessage,args);
        }
    }

   public async Task RecordListenAsync(long userId,long songId,long artistId)
    {
        await RunAsync( graph => graph.Cypher
            .Merge("(user:User {userId: $userId})")
            .Merge("(song:Song {songId: $songId})")
            .Merge("(artist:Artist {artistId: $artistId})")
            .Merge("(song)-[:BY]->(artist)")
            .Merge("(user)-[listened:LISTENED_TO]->(song)")
            .OnCreate().Set("listened.count = 1, listened.lastAt = datetime()")
            .OnMatch().Set("listened.count = coalesce(listened.count, 0) + 1, listened.lastAt = datetime()")
            .WithParam("userId", userId)
            .WithParam("songId", songId)
            .WithParam("artistId", artistId)
            .ExecuteWithoutResultsAsync(),
            "Neuspesno upisivanje slusanja korisnika {UserId} i pesme {SongId} u Neo4j",userId,songId);
    }

    public async Task DeleteUserAsync(long userId)
    {
        await RunAsync(graph => graph.Cypher
        .Match("(user:User {userId: $userId})")
        .WithParam("userId", userId)
        .DetachDelete("user")//brise cvor i sve njegove veze
        .ExecuteWithoutResultsAsync(),
        "Neuspesno brisanje korisnika {userId} iz neo4j",userId
        );
    }

     public async Task DeleteSongAsync(long songId)
    {
        await RunAsync(graph => graph.Cypher
            .Match("(song:Song {songId: $songId})")
            .WithParam("songId", songId)
            .DetachDelete("song")
            .ExecuteWithoutResultsAsync(),
            "Neuspesno brisanje pesme {SongId} iz Neo4j",songId);
    }
    public async Task DeleteArtistAsync(long artistId)
    {
        await RunAsync(graph => graph.Cypher
            .Match("(artist:Artist {artistId: $artistId})")
            .OptionalMatch("(song:Song)-[:BY]->(artist)")
            .WithParam("artistId", artistId)
            .DetachDelete("song, artist")
            .ExecuteWithoutResultsAsync(),
            "Neuspesno brisanje izvodjaca {ArtistId} iz Neo4j",artistId);
    }
}