using KeywordFighting.Game;
using Microsoft.Extensions.DependencyInjection;

namespace KeywordFighting.Configuration;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddKeywordFightingInfrastructure(this IServiceCollection services) => services
        .AddSingleton<IAppContext, AppContext>()
        .AddSingleton<IGameEngine, GameEngine>();

}