using FakeItEasy;
using FluentAssertions;
using KeywordFighting.Model;
using Microsoft.Extensions.Logging;

namespace KeywordFighting.ApplicationTests;

public class AttackCalculatorTests
{
    private readonly AttackCalculator _sut = new(A.Fake<ILogger<AttackCalculator>>());

    [Fact]
    public void Should_ResolveAttack()
    {
        var defender = new Character
        {
            Weapon = new Weapon("Miecz treningowy", 1, 0.5, 0, 0.5, 1),
            Armor = new Armor("Koszula", 2, 1, 1),
            Bracers = new Bracers("Skórzane karwasze", 3, 2, 2)
        };
        var attacker = new Enemy
        {
            Weapon = new Weapon("Włócznia", 2, 1, 1.5, 1, 2),
            Helmet = new Helmet("Łebka", 2, 2, 3),
            Armor = new Armor("Koszula", 2, 1, 1),
            Bracers = new Bracers("Rękawice", 2, 1, 1),
            Greaves = new Greaves("Kalesony", 2, 1, 1)
        };
        var attackerCard = new FightCard
        {
            Attack = new AttackStats("Cios górny", TargetEnum.Hands, new Power(0.5, 0, 0.5), new Effectiveness(-1, 1, 1, 0, 1), 7)
        };
        var defenderCard = new FightCard
        {
            Defense = new DefenseStats("Parada", new Effectiveness(1, 0, 0, 0, 0))
        };
        var outcome = _sut.ResolveAttack(attacker, attackerCard, defender, defenderCard) as SuccessfulAttackOutcome;
        outcome.Should().NotBeNull();
        outcome.Damage.Count.Should().Be(7);
    }

    [Fact]
    public void Should_GetWeaponMultiplier()
    {
        var weapon = new Weapon("Włócznia", 2, 1, 1.5, 1, 2);
        var attackAdvantage = new Power(0.5, 0, 0.5);
        var armor = new Bracers("Skórzane karwasze", 3, 2, 2);
        var outcome = _sut.GetWeaponMultiplier(weapon, attackAdvantage, armor);
        outcome.Should().Be(1);
    }

    [Fact]
    public void Should_GetWeaponMultiplier_2()
    {
        var weapon = new Weapon("Nóż", 1, 0, 0.5, 0, 0);
        var attackAdvantage = new Power(0.5, 0, 0.5);
        var armor = new Helmet("Kaptur", 2, 1, 1);
        var outcome = _sut.GetWeaponMultiplier(weapon, attackAdvantage, armor);
        outcome.Should().Be(0.5);
    }

    [Fact]
    public void Should_ResolveCounterattack()
    {
        var defender = new Character
        {
            Weapon = new Weapon("Młot", 2, 2.5, 2, 2, 2)
        };
        var attacker = new Enemy
        {
            Weapon = new Weapon("Oszczep", 1, 1, 1.5, 1, 2),
            Armor = new Armor("Brygantyna", 3, 3, 4)
        };
        var attackerCard = new FightCard
        {
            Attack = new AttackStats("Cios górny", TargetEnum.Hands, new Power(0.5, 0, 0.5), new Effectiveness(-1, 1, 1, 0, 1), 7)
        };
        var defenderCard = new FightCard
        {
            Defense = new DefenseStats("Finta", new Effectiveness(0, 0, 0, 0, 1))
        };
        var outcome = _sut.ResolveAttack(attacker, attackerCard, defender, defenderCard) as FailedAttackOutcome;
        outcome.Should().NotBeNull();
        outcome.CounterattackDamage.Count.Should().Be(0.5);
    }

    [Fact]
    public void Should_GetCounterattackWeaponMultiplier()
    {
        var weapon = new Weapon("Młot", 2, 2.5, 2, 2, 2);
        var armor = new Armor("Brygantyna", 3, 3, 4);
        var outcome = _sut.GetWeaponMultiplier(weapon.Power.Counterattack!.Value, armor);
        outcome.Should().Be(0.5);
    }
}
