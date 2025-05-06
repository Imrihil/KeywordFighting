using KeywordFighting.Model;

namespace KeywordFighting;

public interface IAppContext
{
    IReadOnlyCollection<FightCard> FightCards { get; }
    IReadOnlyCollection<Equipment> Equipments { get; }
    IEnumerable<T> GetEquipment<T>() where T : Equipment;

    Task LoadAsync(string combatPath, string equipmentPath, CancellationToken cancellationToken);
}