namespace KeywordFighting.Model;

public record Equipment(string Name, Power Power, short Cost);

public record Weapon(string Name, Power Power, Power CounterattackPower, short Cost) : Equipment(Name, Power, Cost)
{
    public static Weapon None => new("Ręce", new Power(0, 0, 0), new Power(0, 0, 0), 0);
    public static Weapon Default => new("Krótki miecz", new Power(0, 1, 1), new Power(0, 1, 1), 1);
}

public record Armor(string Name, Power Power, short Cost) : Equipment(Name, Power, Cost)
{
    public static Armor None => new("Nic", new Power(0, 0, 0), 0);
    public static Armor Default => new("Koszulka", new Power(1, 1, 1), 1);
}

public record Helmet(string Name, Power Power, short Cost) : Equipment(Name, Power, Cost)
{
    public static Helmet None => new("Nic", new Power(0, 0, 0), 0);
    public static Helmet Default => new("Kapelusz", new Power(1, 1, 1), 1);
}

public record Bracers(string Name, Power Power, short Cost) : Equipment(Name, Power, Cost)
{
    public static Bracers None => new("Nic", new Power(0, 0, 0), 0);
    public static Bracers Default => new("Rękawy", new Power(1, 1, 1), 1);
}

public record Greaves(string Name, Power Power, short Cost) : Equipment(Name, Power, Cost)
{
    public static Greaves None => new("Nic", new Power(0, 0, 0), 0);
    public static Greaves Default => new("Kalesony", new Power(1, 1, 1), 1);
}

public record Power
{
    public short Bludgeoning { get; set; }
    public short Piercing { get; set; }
    public short Slashing { get; set; }

    public Power() { }

    public Power(short bludgeoning, short piercing, short slashing)
    {
        Bludgeoning = bludgeoning;
        Piercing = piercing;
        Slashing = slashing;
    }

    public short Get(DamageType type) => type switch
    {
        DamageType.Any => Math.Max(Math.Max(Bludgeoning, Piercing), Slashing),
        DamageType.Bludgeoning => Bludgeoning,
        DamageType.Piercing => Piercing,
        DamageType.Slashing => Slashing,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };
}