using Microsoft.Extensions.DependencyInjection;

namespace KeywordFighting.Configuration;
public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddKeywordFightingApplication(this IServiceCollection services) => services
        .AddScoped<IAttackCalculator, AttackCalculator>()
        .AddScoped<IGameContext, GameContext>()
        .AddScoped<IGameSetupEngine, GameSetupEngine>()
        .AddScoped<IGameEngine, GameEngine>();
}