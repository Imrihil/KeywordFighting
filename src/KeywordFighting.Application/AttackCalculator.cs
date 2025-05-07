using KeywordFighting.Model;
using Microsoft.Extensions.Logging;

namespace KeywordFighting;
internal class AttackCalculator(ILogger<AttackCalculator> logger) : IAttackCalculator
{
    public AttackOutcome ResolveAttack(Character attacker, FightCard attackerCard, Character defender, FightCard defenderCard)
    {
        var attackMultiplier = (attacker.IsStrengthened ? 2 : 1)
                               * GetWeaponMultiplier(attacker.Weapon, attackerCard.Attack.Advantage, defender.GetArmorByTarget(attackerCard.Attack.Target));
        var healingMultiplier = attacker.IsStrengthened ? 2 : 1;
        var counterattackMultiplier = (attacker.CounterattackResistance ? 0 : 1)
                                      * GetWeaponMultiplier(defender.Weapon.Power.Counterattack ?? 0, attacker.GetArmorByTarget(TargetEnum.Torso));

        return attackerCard.Attack.GetOutcome(attacker, defender, defenderCard.Defense, attackMultiplier,
            healingMultiplier, counterattackMultiplier, defender.IsStunned, defender.Shield != null);
    }

    public string ApplyAttackResults(AttackOutcome outcome, Deck<FightCard> deck)
    {
        logger.LogDebug("{outcome}", outcome);
        switch (outcome)
        {
            case SuccessfulAttackOutcome successfulAttackOutcome:
                return ResolveSuccessfulAttack(successfulAttackOutcome, deck);
            case FailedAttackOutcome failedAttackOutcome:
                return ResolveFailedAttack(failedAttackOutcome, deck);
            default:
                logger.LogError("Unknown attack outcome type: {type}.", outcome.GetType().FullName);
                return "[Błąd] Nieznany typ rezultatu ataku!";
        }
    }

    public double GetWeaponMultiplier(Weapon weapon, Power? attackAdvantage, Equipment armor) =>
        Math.Pow(2, (int)Math.Floor((weapon.Power + (attackAdvantage ?? Power.Zero) - armor.Power).Max));

    public double GetWeaponMultiplier(double weaponPower, Equipment armor) =>
        Math.Pow(2, (int)Math.Floor(weaponPower - armor.Power.Min));

    private static string ResolveSuccessfulAttack(SuccessfulAttackOutcome outcome, Deck<FightCard> deck)
    {
        outcome.Defender.ApplyFailedDefense(outcome, deck);
        outcome = outcome.Attacker.ApplySuccessfulAttack(outcome);
        return GetSuccessfulAttackDescription(outcome);
    }

    private static string ResolveFailedAttack(FailedAttackOutcome outcome, Deck<FightCard> deck)
    {
        if (!outcome.IsInitiativeCaptured)
            return "Nie udało się przełamać obrony przeciwnika, jednak inicjatywa nadal jest po stronie atakującego.";

        outcome = outcome.Defender.ApplySuccessfulDefense(outcome);
        outcome = outcome.Attacker.ApplyFailedAttack(outcome, deck);

        if (!outcome.IsInitiativeCaptured)
            return "Zaatakowany był w stanie uniknąć ciosów i otrząsnąć się z ogłuszenia.";

        return "Zaatakowany był w stanie uniknąć wszelkich obrażeń i przejąć inicjatywę."
               + (outcome.CounterattackDamage > 0
                   ? $" Ponadto wyprowadził skuteczny kontratak zadając {outcome.CounterattackDamage.SeriousWounds} poważnych obrażeń{(outcome.CounterattackDamage.LightWounds > 0 ? $" i {outcome.CounterattackDamage.LightWounds} lekkie." : ".")}"
                   : "");
    }

    private static string GetSuccessfulAttackDescription(SuccessfulAttackOutcome outcome)
    {
        List<string> descriptions = [];
        if (outcome.Damage.SeriousWounds > 0 || outcome.Damage.LightWounds > 0)
            descriptions.Add($"Atak dosięgnął celu zadając {outcome.Damage.SeriousWounds} poważnych obrażeń{(outcome.Damage.LightWounds > 0 ? $" i {outcome.Damage.LightWounds} lekkie" : "")}{(outcome.IsStunning ? " oraz ogłuszając przeciwnika" : "")}.");
        else if (outcome.IsStunning)
            descriptions.Add("Atak ogłuszył przeciwnika.");

        if (outcome.IsStrengthening && outcome.AddCounterattackResistance)
            descriptions.Add("Następny atak zada podwójne obrażenia i jest odporny na obrażenia z kontrataku.");
        else if (outcome.IsStrengthening)
            descriptions.Add("Następny atak zada podwójne obrażenia.");
        else if (outcome.AddCounterattackResistance)
            descriptions.Add("Następny atak jest odporny na obrażenia z kontrataku.");

        if (outcome.Healing.Count > 0)
            descriptions.Add($"Chwila oddechu pozwoliła na zignorowanie {outcome.Healing.SeriousWounds} poważnych ran{(outcome.Healing.LightWounds > 0 ? $" i {outcome.Healing.LightWounds} lekkiej" : "")} do końca walki.");

        return string.Join(" ", descriptions);
    }
}