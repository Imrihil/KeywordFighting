namespace KeywordFighting.Model;

public record Equipment(string Type, string Name, Power Power, short Cost);

public record Weapon(string Name, Power Power, short Cost) : Equipment("weapon", Name, Power, Cost)
{
    public const string TypeName = "weapon";
    public static Weapon Default => new("Ręce", Power.Zero, 0);
}

public record Armor(string Name, Power Power, short Cost) : Equipment("armor", Name, Power, Cost)
{
    public const string TypeName = "armor";
    public static Armor Default => new("Nic", Power.Zero, 0);
}

public record Helmet(string Name, Power Power, short Cost) : Equipment("helmet", Name, Power, Cost)
{
    public const string TypeName = "helmet";
    public static Helmet Default => new("Nic", Power.Zero, 0);
}

public record Bracers(string Name, Power Power, short Cost) : Equipment("bracers", Name, Power, Cost)
{
    public const string TypeName = "bracers";
    public static Bracers Default => new("Nic", Power.Zero, 0);
}

public record Greaves(string Name, Power Power, short Cost) : Equipment("greaves", Name, Power, Cost)
{
    public const string TypeName = "greaves";
    public static Greaves Default => new("Nic", Power.Zero, 0);
}

public record Power
{
    public static Power Zero => new(0, 0, 0);

    public double Bludgeoning { get; set; }
    public double Piercing { get; set; }
    public double Slashing { get; set; }
    public double? Counterattack { get; set; }
    private double[] AllPowers => [Bludgeoning, Piercing, Slashing];
    public double Max => AllPowers.Max();
    public double Min => AllPowers.Min();
    public IEnumerable<DamageType> Advantages => Min == Max ? [] : new List<DamageType?>([
        Bludgeoning == Max ? DamageType.Bludgeoning : null,
        Piercing == Max ? DamageType.Piercing : null,
        Slashing == Max ? DamageType.Slashing : null
    ]).OfType<DamageType>();

    public Power() { }

    public Power(double bludgeoning, double piercing, double slashing, double? counterattack = null)
    {
        Bludgeoning = bludgeoning;
        Piercing = piercing;
        Slashing = slashing;
        Counterattack = counterattack;
    }

    public static Power operator +(Power power1, Power power2) => new Power(
        power1.Bludgeoning + power2.Bludgeoning,
        power1.Piercing + power2.Piercing,
        power1.Slashing + power2.Slashing,
        power1.Counterattack + power2.Counterattack);

    public static Power operator -(Power power1, Power power2) => new Power(
        power1.Bludgeoning - power2.Bludgeoning,
        power1.Piercing - power2.Piercing,
        power1.Slashing - power2.Slashing,
        power1.Counterattack - power2.Counterattack);
}

public enum DamageType
{
    Any,
    Bludgeoning,
    Piercing,
    Slashing
}