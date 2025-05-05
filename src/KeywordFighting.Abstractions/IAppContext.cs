using KeywordFighting.Model;

namespace KeywordFighting;

public interface IAppContext
{
    public FightCardDeck FightDeck { get; }
    public List<Equipment> Equipments { get; }
    public Character Character { get; }
    public Enemy Enemy { get; }

    public Task LoadAsync(string combatPath, string equipmentPath, CancellationToken cancellationToken);
}