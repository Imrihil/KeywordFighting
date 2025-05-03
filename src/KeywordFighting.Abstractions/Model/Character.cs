namespace KeywordFighting.Model;

public record Character
{
    private static ulong _id = 0;
    public string Name { get; set; } = $"Unknown {++_id}";
    public int FullHandSize { get; set; } = 5;
    public List<Card> Hand { get; set; } = new();
    public List<EquipmentCard> Equipment { get; set; } = new();
    public int MissingCards => FullHandSize - Hand.Count;
    public int Wounds => Hand.OfType<WoundCard>().Count();
    public int FightCards => Hand.OfType<FightCard>().Count();
    public bool CounterattackResistance { get; set; }
    public bool IsStrengthened { get; set; }
    public bool HasInitiative { get; set; }
}