namespace KeywordFighting.Configuration;
public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddKeywordFighting(this IServiceCollection services) => services
        .AddScoped<IGameContextProvider, GameContextProvider>();
}