namespace KeywordFighting.Model;

public record FightCard : Card
{
    public AttackStats Attack { get; set; }
    public DefenseStats Defense { get; set; }
}

public record AttackStats
{
    public string Name { get; set; }
    public string Description { get; set; }
    public short? Block { get; set; }
    public short? Repulse { get; set; }
    public short? Dodge { get; set; }
    public short? Capture { get; set; }
    public short? Counterattack { get; set; }
    public string HitDescription { get; set; }
    public string Target { get; set; }
    public double? Damage { get; set; }
    public short? Stun { get; set; }
    public short? CounterattackResistance { get; set; }
    public short? Strengthen { get; set; }
    public double? Healing { get; set; }
}

public record DefenseStats
{
    public string Name { get; set; }
    public string Description { get; set; }
    public short? Block { get; set; }
    public short? Repulse { get; set; }
    public short? Dodge { get; set; }
    public short? Capture { get; set; }
    public short? Counterattack { get; set; }
}