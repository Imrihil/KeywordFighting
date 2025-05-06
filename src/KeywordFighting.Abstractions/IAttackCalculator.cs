using KeywordFighting.Model;

namespace KeywordFighting;
public interface IAttackCalculator
{
    double GetWeaponMultiplier(Weapon weapon, Power attackAdvantage, Equipment armor);
    AttackOutcome ResolveAttack(Character attacker, FightCard attackerCard, Character defender, FightCard defenderCard);
    string? ApplyAttackResults(AttackOutcome outcome, Deck<FightCard> deck);
    double GetWeaponMultiplier(double weaponPower, Equipment armor);
}