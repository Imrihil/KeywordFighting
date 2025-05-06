using KeywordFighting.Model;

namespace KeywordFighting;

public interface IGameContext
{
    FightCardDeck FightDeck { get; }
    Character Character { get; }
    Enemy Enemy { get; }
}