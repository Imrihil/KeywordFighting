using KeywordFighting.Game;
using Microsoft.Extensions.DependencyInjection;

namespace KeywordFighting.Configuration;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddKeywordFightingInfrastructure(this IServiceCollection services) => services
        .AddSingleton<IAppContext, AppContext>()
        .AddScoped<IGameContext, GameContext>()
        .AddScoped<IGameSetupEngine, GameSetupEngine>()
        .AddScoped<IGameEngine, GameEngine>();
}