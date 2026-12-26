using DotNetEnv;

namespace nbp.Infrastructure.Neo4j;

public class Neo4jConfiguration
{
    public string Uri { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string Database { get; init; } = string.Empty;

    public static Neo4jConfiguration Load(string contentRootPath)
    {
        // .env se nalazi jedan direktorijum iznad backend-a
        var envPath = Path.GetFullPath(Path.Combine(contentRootPath, "..", ".env"));

        Env.Load(envPath);

        var config = new Neo4jConfiguration
        {
            Uri = Environment.GetEnvironmentVariable("NEO4J_URI") ?? string.Empty,
            Username = Environment.GetEnvironmentVariable("NEO4J_USERNAME") ?? string.Empty,
            Password = Environment.GetEnvironmentVariable("NEO4J_PASSWORD") ?? string.Empty,
            Database = Environment.GetEnvironmentVariable("NEO4J_DATABASE") ?? string.Empty
        };

        config.Validate();

        return config;
    }
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Uri))
            throw new InvalidOperationException("Neo4j URI is required");

        if (string.IsNullOrWhiteSpace(Username))
            throw new InvalidOperationException("Neo4j username is required");

        if (string.IsNullOrWhiteSpace(Password))
            throw new InvalidOperationException("Neo4j password is required");

        if (string.IsNullOrWhiteSpace(Database))
            throw new InvalidOperationException("Neo4j database is required");
    }
}