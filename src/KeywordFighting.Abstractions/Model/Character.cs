namespace KeywordFighting.Model;
public record Character
{
    private static ulong _id;
    public string Name { get; set; }
    public int FullHandSize { get; set; } = 4;
    public Weapon Weapon { get; set; } = Weapon.Default;
    public Shield? Shield { get; set; } = Shield.Default;
    public Helmet Helmet { get; set; } = Helmet.Default;
    public Armor Armor { get; set; } = Armor.Default;
    public Bracers Bracers { get; set; } = Bracers.Default;
    public Greaves Greaves { get; set; } = Greaves.Default;

    public Hand Hand { get; set; } = new();
    public int MissingCards => FullHandSize - Hand.Count;

    public bool CounterattackResistance { get; set; }
    public bool IsStrengthened { get; set; }
    public bool IsStunned => Hand.Stun != null;
    public bool HasInitiative { get; set; }
    public bool IsConscious => Hand.WoundsCount < FullHandSize;
    public double Health => Math.Max(0, FullHandSize - Hand.WoundsCount + (Hand.LightWound != null ? 0.5 : 0));

    public Character() => Name = $"Unknown {++_id}";

    public Character(string name) => Name = name;

    public SuccessfulAttackOutcome ApplySuccessfulAttack(SuccessfulAttackOutcome outcome)
    {
        IsStrengthened = outcome.IsStrengthening;
        CounterattackResistance = outcome.AddCounterattackResistance;
        return outcome with { Healing = Hand.Heal(outcome) };
    }

    public FailedAttackOutcome ApplyFailedAttack(FailedAttackOutcome outcome, Deck<FightCard> deck)
    {
        if (CounterattackResistance)
            outcome = outcome with
            {
                CounterattackDamage = new Damage(0)
            };

        ApplyDamage(outcome.CounterattackDamage, deck);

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

        if (Hand.TryRemoveStun())
            return outcome with
            {
                IsInitiativeCaptured = false,
                CounterattackDamage = new Damage(0)
            };

        HasInitiative = true;
        return outcome;
    }

    public void ApplyFailedDefense(SuccessfulAttackOutcome outcome, Deck<FightCard> deck)
    {
        ApplyDamage(outcome.Damage, deck);
        if (outcome.IsStunning && !IsStunned)
            Hand.AddStun();
    }

    private void ApplyDamage(Damage damage, Deck<FightCard> deck)
    {
        for (var i = 0; i < damage.SeriousWounds; i++)
            Hand.AddSeriousWound();

        for (var i = 0; i < damage.LightWounds; i++)
            Hand.AddLightWound();

        Hand.DiscardRandom(Hand.Count - FullHandSize, deck);
    }

    public Equipment GetArmorByTarget(TargetEnum target) => target switch
    {
        TargetEnum.Head => Helmet,
        TargetEnum.Torso => Armor,
        TargetEnum.Hands => Bracers,
        TargetEnum.Legs => Greaves,
        _ => Armor
    };

    public void DrawCards(Deck<FightCard> deck) =>
        Hand.Draw(deck, MissingCards);

    public void Discard(FightCard card, Deck<FightCard> deck) =>
        Hand.Discard(card, deck);

    public void Equip(List<Equipment> equipments)
    {
        foreach (var equipment in equipments)
            switch (equipment)
            {
                case Weapon weapon:
                    Weapon = weapon;
                    break;
                case Shield shield:
                    Shield = shield;
                    break;
                case Armor armor:
                    Armor = armor;
                    break;
                case Helmet helmet:
                    Helmet = helmet;
                    break;
                case Bracers bracers:
                    Bracers = bracers;
                    break;
                case Greaves greaves:
                    Greaves = greaves;
                    break;
            }
    }
}

public record Enemy : Character
{
    public FightCard? NextFightCard => Hand.Fights.FirstOrDefault();

    public Enemy() { }
    public Enemy(string name) : base(name) { }
}

public class Hand
{
    public int Count => _cards.Count;

    public IEnumerable<FightCard> Fights => _cards.OfType<FightCard>();
    public int FightsCount => Fights.Count();

    public IEnumerable<WoundCard> Wounds => _cards.OfType<WoundCard>();
    public int WoundsCount => Wounds.Count();

    public LightWoundCard? LightWound => _cards.OfType<LightWoundCard>().FirstOrDefault();
    public StunCard? Stun => _cards.OfType<StunCard>().FirstOrDefault();

    public Damage Heal(SuccessfulAttackOutcome outcome)
    {
        var healedSeriousWounds = Wounds.Take(outcome.Healing.SeriousWounds).ToArray();
        foreach (var seriousWound in healedSeriousWounds)
            _cards.Remove(seriousWound);

        var lightWoundCard = LightWound;
        if (lightWoundCard == null || outcome.Healing.LightWounds == 0)
            return new Damage(healedSeriousWounds.Length);

        _cards.Remove(lightWoundCard);
        return new Damage(healedSeriousWounds.Length + 0.5);
    }

    private readonly List<Card> _cards = [];

    public void Draw(Deck<FightCard> deck, int count) =>
        _cards.AddRange(deck.Draw(count));

    public void Discard(FightCard card, Deck<FightCard> deck)
    {
        if (_cards.Remove(card))
            deck.Discard(card);
    }

    public void DiscardRandom(int count, Deck<FightCard> deck)
    {
        var remainingFightCard = FightsCount;
        for (var i = 0; i < count && remainingFightCard > 0; ++i)
        {
            var idx = Random.Shared.Next(0, remainingFightCard);
            var card = Fights.Skip(idx).First();
            Discard(card, deck);
            --remainingFightCard;
        }
    }

    public bool TryRemoveStun()
    {
        var stun = Stun;
        if (stun == null)
            return false;

        _cards.Remove(stun);
        return true;
    }

    public void AddStun() =>
        _cards.Add(new StunCard());

    public void AddSeriousWound() =>
        _cards.Add(new SeriousWoundCard());

    public void AddLightWound()
    {
        var lightWound = LightWound;
        if (lightWound == null)
            _cards.Add(new LightWoundCard());
        else
        {
            _cards.Remove(lightWound);
            AddSeriousWound();
        }
    }
}