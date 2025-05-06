using KeywordFighting.Model;

namespace KeywordFighting;
internal class GameContext(IAppContext context) : IGameContext
{
    public Deck<FightCard> FightDeck { get; } = new(context.FightCards);
    public Character Character { get; } = new("Gracz");
    public Enemy Enemy { get; } = new("Wróg");
}