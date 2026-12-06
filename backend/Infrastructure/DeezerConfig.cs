namespace nbp.Infrastructure.Deezer;

public static class DeezerConfig
{
    public static IServiceCollection AddDeezer(this IServiceCollection services)
    {
        services.AddHttpClient<IDeezerService, DeezerService>(client =>
        {
            client.BaseAddress = new Uri("https://api.deezer.com/");
            client.Timeout = TimeSpan.FromSeconds(10);//10//50
        });
        return services;
    }
}