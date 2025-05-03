using KeywordFighting.Model;

namespace KeywordFighting;

public interface IAppContext
{
    public Deck<FightCard> FightDeck { get; }
    public List<EquipmentCard> Equipments { get; }
    public List<Character> Character { get; }
    public List<Character> Enemy { get; }

    public Task LoadAsync(string path, CancellationToken cancellationToken);
}