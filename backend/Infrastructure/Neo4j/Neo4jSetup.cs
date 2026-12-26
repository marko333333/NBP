using Neo4jClient;

namespace nbp.Infrastructure.Neo4j;

public static class Neo4jSetup
{
    public static async Task AddNeo4jAsync(
        this IServiceCollection services,
        string contentRootPath)
    {
        var config = Neo4jConfiguration.Load(contentRootPath);

        var client = new BoltGraphClient(
            new Uri(config.Uri),
            config.Username,
            config.Password
        );

        client.DefaultDatabase = config.Database;

        await client.ConnectAsync();

        services.AddSingleton<IGraphClient>(client);
    }
}