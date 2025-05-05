namespace KeywordFighting.Model;

public record Equipment
{
    public string Type { get; set; }
    public string Name { get; set; }
    public Power Power { get; set; } = new();
    public double Cost { get; set; }

    public Equipment() { }
    public Equipment(string type, string name, Power power, double cost)
    {
        Type = type;
        Name = name;
        Power = power;
        Cost = cost;
    }
}

public record Weapon : Equipment
{
    public const string TypeName = "weapon";
    public static Weapon Default => new("Ręce", Power.Zero, 0);

    public Weapon() { }
    public Weapon(string name, Power power, double cost)
        : base(TypeName, name, power, cost)
    { }
}

public record Armor : Equipment
{
    public const string TypeName = "armor";
    public static Armor Default => new("Nic", Power.Zero, 0);

    public Armor() { }
    public Armor(string name, Power power, double cost)
        : base(TypeName, name, power, cost)
    { }
}

public record Helmet : Equipment
{
    public const string TypeName = "helmet";
    public static Helmet Default => new("Nic", Power.Zero, 0);

    public Helmet() { }
    public Helmet(string name, Power power, double cost)
        : base(TypeName, name, power, cost)
    { }
}

public record Bracers : Equipment
{
    public const string TypeName = "bracers";
    public static Bracers Default => new("Nic", Power.Zero, 0);

    public Bracers() { }
    public Bracers(string name, Power power, double cost)
        : base(TypeName, name, power, cost)
    { }
}

public record Greaves : Equipment
{
    public const string TypeName = "greaves";
    public static Greaves Default => new("Nic", Power.Zero, 0);

    public Greaves() { }
    public Greaves(string name, Power power, double cost)
        : base(TypeName, name, power, cost)
    { }
}

public record Power
{
    public static Power Zero => new(0, 0, 0);

    public double? Bludgeoning { get; set; }
    public double? Piercing { get; set; }
    public double? Slashing { get; set; }
    public double? Counterattack { get; set; }
    private double[] AllPowers => [Bludgeoning ?? 0, Piercing ?? 0, Slashing ?? 0];
    public double Max => AllPowers.Max();
    public double Min => AllPowers.Min();
    public IEnumerable<DamageType> Advantages => Min == Max ? [] : new List<DamageType?>([
        Bludgeoning == Max ? DamageType.Bludgeoning : null,
        Piercing == Max ? DamageType.Piercing : null,
        Slashing == Max ? DamageType.Slashing : null
    ]).OfType<DamageType>();

    public Power() { }

    public Power(double? bludgeoning, double? piercing, double? slashing, double? counterattack = null)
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