using KeywordFighting.Model;

namespace KeywordFighting;
internal class GameContext(IAppContext context) : IGameContext
{
    public Deck<FightCard> FightDeck { get; } = new(context.FightCards);
    public Character Character { get; } = new("Gracz");
    public Enemy Enemy { get; } = new("Wróg");

    public string GetDescription() => GetFullDescription(Character) + Environment.NewLine + GetFullDescription(Enemy);
    private static string GetFullDescription(Character character) =>
        character.Description
        + (character.Weapon != Weapon.Default ? ", " + character.Weapon.GetDescription() : "")
        + (character.Shield != Shield.Default && character.Shield != null ? ", " + character.Shield.GetDescription() : "")
        + (character.Armor != Armor.Default ? ", " + character.Armor.GetDescription() : "")
        + (character.Helmet != Helmet.Default ? ", " + character.Helmet.GetDescription() : "")
        + (character.Bracers != Bracers.Default ? ", " + character.Bracers.GetDescription() : "")
        + (character.Greaves != Greaves.Default ? ", " + character.Greaves.GetDescription() : "");
}