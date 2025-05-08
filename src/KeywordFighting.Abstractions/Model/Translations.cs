namespace KeywordFighting.Model;
public static class Translations
{
    public static string GetDescription(DamageType type) => type switch
    {
        DamageType.Bludgeoning => "miażdżone",
        DamageType.Piercing => "kłute",
        DamageType.Slashing => "cięte",
        DamageType.Counterattack => "kontratak",
        _ => "*"
    };
}