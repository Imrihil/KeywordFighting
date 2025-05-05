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
    public Effectiveness Effectiveness { get; set; }
    public string HitDescription { get; set; }
    public string TargetRaw { get; set; }
    public TargetEnum Target => Enum.TryParse(TargetRaw, out TargetEnum @enum) ? @enum : TargetEnum.Torso;
    public double? Damage { get; set; }
    public string DamageTypeRaw { get; set; }
    public DamageType DamageType => Enum.TryParse(DamageTypeRaw, out DamageType @enum) ? @enum : DamageType.Any;
    public short? Stun { get; set; }
    public short? CounterattackResistance { get; set; }
    public short? Strengthen { get; set; }
    public double? Healing { get; set; }

    public AttackOutcome GetOutcome(DefenseStats defense, double attackMultiplier, double healingMultiplier, double counterattackMultiplier, bool wasTargetStunned)
    {
        var outcome = Effectiveness * defense.Effectiveness;
        return outcome switch
        {
            > 0 => new FailedAttackOutcome(true,
                new Damage(outcome * defense.Effectiveness.Counterattack ?? 0)),
            < 0 => new SuccessfulAttackOutcome(
                new Damage(attackMultiplier * (
                    (-outcome * Damage ?? 0) +
                    (Stun > 0 ? (-outcome * Stun ?? 0) - (wasTargetStunned ? 0 : 1) : 0))),
                !wasTargetStunned && Stun > 0,
                CounterattackResistance > 0,
                Strengthen > 0,
                new Damage(healingMultiplier * (-outcome * Healing ?? 0))),
            _ => new FailedAttackOutcome(false, new Damage(0))
        };
    }
}

public record DefenseStats
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Effectiveness Effectiveness { get; set; }
}

public record Effectiveness
{
    public short? Block { get; set; }
    public short? Repulse { get; set; }
    public short? Dodge { get; set; }
    public short? Capture { get; set; }
    public short? Counterattack { get; set; }

    public static int operator *(Effectiveness attack, Effectiveness defense) =>
        (attack.Block ?? 0) * (defense.Block ?? 0)
        + (attack.Repulse ?? 0) * (defense.Repulse ?? 0)
        + (attack.Dodge ?? 0) * (defense.Dodge ?? 0)
        + (attack.Capture ?? 0) * (defense.Capture ?? 0)
        + (attack.Counterattack ?? 0) * (defense.Counterattack ?? 0);
}

public abstract record AttackOutcome;

public record SuccessfulAttackOutcome(
    Damage Damage,
    bool IsStunning,
    bool AddCounterattackResistance,
    bool IsStrengthening,
    Damage Healing) : AttackOutcome;

public enum TargetEnum
{
    Torso, Hands, Legs, Head
}

public record FailedAttackOutcome(
    bool IsInitiativeCaptured,
    Damage CounterattackDamage) : AttackOutcome;

public record Damage(double Count)
{
    public int SeriousWounds => (int)Count;
    public int LightWounds => Count - SeriousWounds > 0 ? 1 : 0;

    public static bool operator >(Damage damage, double count) => damage.Count > count;
    public static bool operator <(Damage damage, double count) => damage.Count < count;
    public static bool operator ==(Damage damage, double count) => Math.Abs(damage.Count - count) < 0.000001;
    public static bool operator !=(Damage damage, double count) => Math.Abs(damage.Count - count) > 0.000001;
}

public enum DamageType
{
    Any,
    Bludgeoning,
    Piercing,
    Slashing
}