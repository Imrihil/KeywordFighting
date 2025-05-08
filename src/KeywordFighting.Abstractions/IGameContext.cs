using KeywordFighting.Model;

namespace KeywordFighting;
public interface IGameContext
{
    Deck<FightCard> FightDeck { get; }
    Character Character { get; }
    Enemy Enemy { get; }
    string GetDescription();
}