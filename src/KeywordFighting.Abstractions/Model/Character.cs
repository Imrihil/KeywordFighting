namespace KeywordFighting.Model;

public record Character
{
    private static ulong _id;
    public string Name { get; set; }
    public int FullHandSize { get; set; } = 4;
    public Weapon Weapon { get; set; } = Weapon.Default;
    public Helmet Helmet { get; set; } = Helmet.Default;
    public Armor Armor { get; set; } = Armor.Default;
    public Bracers Bracers { get; set; } = Bracers.Default;
    public Greaves Greaves { get; set; } = Greaves.Default;

    public Hand Hand { get; set; } = new();
    public int MissingCards => FullHandSize - Hand.Count;

    public bool CounterattackResistance { get; set; }
    public bool IsStrengthened { get; set; }
    public bool IsStunned => Hand.OfType<StunCard>().Any();
    public bool HasInitiative { get; set; }
    public bool IsConscious => Hand.WoundsCount < FullHandSize;

    public Character() => Name = $"Unknown {++_id}";

    public Character(string name) => Name = name;

    public void AddCards(IEnumerable<FightCard> cards) => Hand.AddRange(cards);

    public SuccessfulAttackOutcome ApplySuccessfulAttack(SuccessfulAttackOutcome outcome)
    {
        IsStrengthened = outcome.IsStrengthening;
        CounterattackResistance = outcome.AddCounterattackResistance;
        return outcome with { Healing = Hand.Heal(outcome) };
    }

    public FailedAttackOutcome ApplyFailedAttack(FailedAttackOutcome outcome)
    {
        if (CounterattackResistance)
            outcome = outcome with { CounterattackDamage = new Damage(0) };

        ApplyDamage(outcome.CounterattackDamage);

        IsStrengthened = false;
        CounterattackResistance = false;
        if (outcome.IsInitiativeCaptured)
            HasInitiative = false;

        return outcome;
    }

    public FailedAttackOutcome ApplySuccessfulDefense(FailedAttackOutcome outcome)
    {
        if (!outcome.IsInitiativeCaptured)
            return outcome;

        var stun = Hand.Stun;
        if (stun != null)
        {
            Hand.Remove(stun);
            return new FailedAttackOutcome(false, new Damage(0));
        }

        HasInitiative = true;
        return outcome;
    }

    public void ApplyFailedDefense(SuccessfulAttackOutcome outcome)
    {
        ApplyDamage(outcome.Damage);
        if (outcome.IsStunning && !IsStunned)
            Hand.Add(new StunCard());
    }

    private void ApplyDamage(Damage damage)
    {
        for (var i = 0; i < damage.SeriousWounds; i++)
            Hand.Add(new SeriousWoundCard());

        for (var i = 0; i < damage.LightWounds; i++)
        {
            var lightWound = Hand.LightWound;
            if (lightWound == null)
                Hand.Add(new LightWoundCard());
            else
            {
                Hand.Remove(lightWound);
                Hand.Add(new SeriousWoundCard());
            }
        }

        var remainingFightCard = Hand.FightsCount;
        while (Hand.Count > FullHandSize && remainingFightCard > 0)
        {
            var idx = Random.Shared.Next(0, remainingFightCard);
            var fightCardToDiscard = Hand.Fights.Skip(idx).First();
            Hand.Remove(fightCardToDiscard);
            --remainingFightCard;
        }
    }

    public Equipment GetArmorByTarget(TargetEnum target) => target switch
    {
        TargetEnum.Head => Helmet,
        TargetEnum.Torso => Armor,
        TargetEnum.Hands => Bracers,
        TargetEnum.Legs => Greaves,
        _ => new Equipment("armor", "Nic", Power.Zero, 0)
    };
}

public record Enemy : Character
{
    public FightCard? NextFightCard => Hand.Fights.FirstOrDefault();

    public Enemy() { }
    public Enemy(string name) : base(name) { }
}

public class Hand() : List<Card>
{
    public IEnumerable<FightCard> Fights => this.OfType<FightCard>();
    public int FightsCount => Fights.Count();

    public IEnumerable<WoundCard> Wounds => this.OfType<WoundCard>();
    public int WoundsCount => Wounds.Count();

    public LightWoundCard? LightWound => this.OfType<LightWoundCard>().FirstOrDefault();
    public StunCard? Stun => this.OfType<StunCard>().FirstOrDefault();

    public Damage Heal(SuccessfulAttackOutcome outcome)
    {
        var healedSeriousWounds = Wounds.Take(outcome.Healing.SeriousWounds).ToArray();
        foreach (var seriousWound in healedSeriousWounds)
            Remove(seriousWound);

        var lightWoundCard = LightWound;
        if (lightWoundCard == null || outcome.Healing.LightWounds == 0)
            return new Damage(healedSeriousWounds.Length);

        Remove(lightWoundCard);
        return new Damage(healedSeriousWounds.Length + 0.5);

    }
}