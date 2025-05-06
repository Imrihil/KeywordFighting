using KeywordFighting.Model;

namespace KeywordFighting;
internal class Engine
{
    protected static int? GetIndex(string action)
    {
        foreach (var s in action.Split())
            if (int.TryParse(s, out var idx))
                return idx;

        return null;
    }

    protected static string GetDescription(Equipment equipment)
    {
        var advantages = equipment.Power.Advantages.Select(GetDescription).ToArray();
        return $"{equipment.Name} ({equipment.Power.Min}"
               + (advantages.Length > 0 ? $", {string.Join(", ", advantages)}" : "")
               + ")";
    }

    protected static string GetDescription(DamageType type) => type switch
    {
        DamageType.Bludgeoning => "miażdżone",
        DamageType.Piercing => "kłute",
        DamageType.Slashing => "cięte",
        DamageType.Counterattack => "kontratak",
        _ => "*"
    };
}