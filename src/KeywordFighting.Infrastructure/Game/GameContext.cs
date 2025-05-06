using KeywordFighting.Model;

namespace KeywordFighting.Game;

internal class GameContext(IAppContext context) : IGameContext
{
    public Deck<FightCard> FightDeck { get; } = new(context.FightCards);
    public Character Character { get; } = new("Player");
    public Enemy Enemy { get; } = new("Enemy");
}