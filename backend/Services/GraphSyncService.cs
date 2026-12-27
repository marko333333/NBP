using Neo4jClient;
using Microsoft.Extensions.Logging;

public class GraphSyncService
{
    private readonly IGraphClient _graphClient;
    private readonly ILogger _logger;

    public GraphSyncService(IGraphClient graphClient, ILogger<GraphSyncService> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    private async Task RunAsync(Func<Task> operation, string errorMessage, params object[] args)
    {
        try
        {
            operation();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, errorMessage,args);
        }
    }

   public async Task RecordListenAsync(long userId,long songId,long artistId)
    {
        await RunAsync(() => _graphClient.Cypher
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
}