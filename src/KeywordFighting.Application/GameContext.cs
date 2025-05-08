using KeywordFighting.Model;

namespace KeywordFighting;
public class GameContext(KeywordFightingContext context) : IGameContext
{
    public bool IsInitialized { get; set; }
    public bool IsFinished { get; set; }
    public bool IsWon { get; set; }
    public string? LastAction { get; set; }
    public string? NextAction { get; set; }
    public string[] AvailableActions { get; set; } = ["Initialize"];

    public List<List<Equipment>> EquipmentPropositions { get; set; } = [];

    public Deck<FightCard> FightDeck { get; } = new(context.FightCards);
    public Character Character { get; } = new("Gracz");
    public Enemy Enemy { get; } = new("Wróg");

    public string GetDescription() => GetFullDescription(Character) + Environment.NewLine + GetFullDescription(Enemy);
    public IEnumerable<T> GetEquipment<T>()
        where T : Equipment =>
        context.GetEquipment<T>();

    private static string GetFullDescription(Character character) =>
        character.Description
        + (character.Weapon != Weapon.Default ? ", " + character.Weapon.GetDescription() : "")
        + (character.Shield != Shield.Default && character.Shield != null ? ", " + character.Shield.GetDescription() : "")
        + (character.Armor != Armor.Default ? ", " + character.Armor.GetDescription() : "")
        + (character.Helmet != Helmet.Default ? ", " + character.Helmet.GetDescription() : "")
        + (character.Bracers != Bracers.Default ? ", " + character.Bracers.GetDescription() : "")
        + (character.Greaves != Greaves.Default ? ", " + character.Greaves.GetDescription() : "");
}