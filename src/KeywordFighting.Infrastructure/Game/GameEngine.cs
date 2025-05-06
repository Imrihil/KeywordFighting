using KeywordFighting.Model;
using Microsoft.Extensions.Logging;

namespace KeywordFighting.Game;

internal class GameEngine(IGameContext context, ILogger<GameEngine> logger) : IGameEngine
{
    public bool IsWon { get; set; }
    public bool IsFinished { get; private set; }

    private bool _isInitialized;

    public async Task<ActionResult> ContinueAsync(string? action, CancellationToken cancellationToken)
    {
        if (IsFinished)
        {
            const string message = "Walka skończona. Nic więcej nie można zrobić. Aby rozpocząć nowe starcie, zrestartuj program.";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            IsFinished = true;
            logger.LogInformation("Cancellation requested.");
            return new ActionResult(false, null);
        }

        if (!context.Character.HasInitiative && !context.Enemy.HasInitiative)
            RandomizeInitiative();

        if (action == null)
        {
            if (_isInitialized)
            {
                logger.LogInformation("Null action after initialization occurred.");
                return new ActionResult(false, null);
            }

            DrawCards();
            _isInitialized = true;
            var message = GetState() + Environment.NewLine + Environment.NewLine +
                          GetIntroduction() + Environment.NewLine +
                          GetActionDescription();
            logger.LogInformation("Game engine initialized!" + Environment.NewLine + message);
            return new ActionResult(true, message);
        }

        logger.LogDebug("User input: {input}", action);

        var actionIndex = GetIndex(action);
        if (actionIndex == null)
        {
            const string message = "[Błąd] Akcja nieprawidłowa. Podaj numer wybranej akcji!";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        logger.LogDebug("Action index: {index}", actionIndex);

        var outcome = ResolveAction(actionIndex.Value, context.Character, context.Enemy);
        if (outcome == null)
        {
            const string message = "[Błąd] Akcja nieprawidłowa, spróbuj jeszcze raz!";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        DrawCards();

        if (!context.Character.IsConscious)
        {
            IsFinished = true;
            var message = GetState() + Environment.NewLine + Environment.NewLine +
                                   outcome + Environment.NewLine +
                                   "Walka skończona. Postać jest nieprzytomna!";
            logger.LogInformation(message);
            return new ActionResult(true, message);
        }

        if (!context.Enemy.IsConscious)
        {
            IsFinished = true;
            IsWon = true;
            var message = GetState() + Environment.NewLine + Environment.NewLine +
                          outcome + Environment.NewLine +
                          "Walka skończona. Przeciwnik został pokonany!";
            logger.LogInformation(message);
            return new ActionResult(true, message);
        }

        var nextMessage = GetState() + Environment.NewLine + Environment.NewLine +
                                outcome + Environment.NewLine +
                                GetActionDescription();
        logger.LogInformation(nextMessage);
        return new ActionResult(true, nextMessage);
    }

    private static int? GetIndex(string action)
    {
        foreach (var s in action.Split())
            if (int.TryParse(s, out var idx))
                return idx;

        return null;
    }

    private void RandomizeInitiative()
    {
        switch (Random.Shared.Next(2))
        {
            case 0:
                logger.LogDebug("Character has initiative.");
                context.Character.HasInitiative = true;
                break;
            case 1:
                logger.LogDebug("Enemy has initiative.");
                context.Enemy.HasInitiative = true;
                break;
        }
    }

    private void DrawCards()
    {
        DrawCards(context.Character);
        DrawCards(context.Enemy);
    }

    private void DrawCards(Character character)
    {
        logger.LogDebug("{character} draw {count} missing cards (wounds: {wounds}, stun: {stun}).", character.Name, character.MissingCards, character.Hand.WoundsCount - (character.Hand.LightWound != null ? 0.5 : 0), character.Hand.Stun != null ? 1 : 0);
        character.DrawCards(context.FightDeck);
    }

    private string GetState() => GetFullDescription(context.Character) + Environment.NewLine + GetFullDescription(context.Enemy);

    private static string GetFullDescription(Character character) =>
        GetDescription(character)
        + (character.Weapon != Weapon.Default ? ", " + GetDescription(character.Weapon) : "")
        + (character.Helmet != Helmet.Default ? ", " + GetDescription(character.Helmet) : "")
        + (character.Armor != Armor.Default ? ", " + GetDescription(character.Armor) : "")
        + (character.Bracers != Bracers.Default ? ", " + GetDescription(character.Bracers) : "")
        + (character.Greaves != Greaves.Default ? ", " + GetDescription(character.Greaves) : "");

    private static string GetDescription(Character character) =>
        (character.HasInitiative ? "=> " : "   ") +
        $"{character.Name}, {character.Health}"
        + $"/{character.FullHandSize} PŻ"
        + (character.IsStunned ? ", ogłuszony" : "")
        + (character.CounterattackResistance ? ", odporny na kontratak" : "")
        + (character.IsStrengthened ? ", obrażenia x2" : "");

    private static string GetDescription(Equipment equipment)
    {
        var advantages = equipment.Power.Advantages.Select(GetDescription).ToArray();
        return $"{equipment.Name} ({equipment.Power.Min}"
               + (advantages.Length > 0 ? $", {string.Join(", ", advantages)}" : "")
               + ")";
    }

    private string GetIntroduction() =>
        "Razem z przeciwnikiem powoli zbliżacie się do siebie, krążąc wokół placu, na którym się znaleźliście. Naprzemiennie wznosicie i opuszczacie Wasze bronie. Mierzycie się czujnym spojrzeniem."
        + (context.Character.HasInitiative
            ? " W końcu zbliżacie się na dostatecznie małą odległość, by przypuścić atak. Wykorzystujesz moment, który daje najwięcej możliwości i nacierasz na wroga."
            : " Nie musisz długo czekać na rozwój sytuacji. Przeciwnik natychmiast do Ciebie doskakuje.");

    private string GetActionDescription() => context.Character.HasInitiative
        ? GetPlayerAttack(context.Character, context.Enemy) : GetPlayerDefense(context.Character, context.Enemy);

    private static string GetPlayerAttack(Character character, Enemy enemy) =>
        "Wybierz atak:" + Environment.NewLine +
        string.Join(Environment.NewLine, character.Hand.Fights.Select((card, i) => GetAttackDescription(card, i, character, enemy)));

    private static string GetAttackDescription(FightCard card, int i, Character attacker, Character defender) =>
        $"{GetAttackDescription(card, i)} [x{GetWeaponMultiplier(attacker.Weapon, defender.GetArmorByTarget(card.Attack.Target), card.Attack.Advantage)}]";

    private static string GetAttackDescription(FightCard card, int i)
    {
        var advantages = card.Attack.Advantage.Advantages.Select(GetDescription).ToArray();
        return $"[{i}] {card.Attack.Name}: {card.Attack.Description} ({card.Attack.TargetRaw}"
               + (advantages.Length > 0 ? $", {string.Join("/", advantages)}" : "")
               + $" [{GetChances(card.Attack.Effectiveness)}]: {GetResults(card.Attack)})";
    }

    private static string GetDescription(DamageType type) => type switch
    {
        DamageType.Bludgeoning => "miażdżone",
        DamageType.Piercing => "kłute",
        DamageType.Slashing => "cięte",
        _ => "*"
    };

    private static string GetChances(Effectiveness effectiveness, bool isDefense = false) =>
        $"{GetChance(effectiveness.Block)}{GetChance(effectiveness.Repulse)}{GetChance(effectiveness.Dodge)}{GetChance(effectiveness.Capture)}{GetChance((isDefense ? -1 : 1) * effectiveness.Counterattack ?? 0)}";

    private static string GetChance(int? chance) => chance switch
    {
        < 0 => "!",
        > 0 => "D",
        _ => " "
    };

    private static string GetResults(AttackStats attack)
    {
        var results = new List<string>();
        if (attack.Damage > 0) results.Add($"{attack.Damage} obrażeń");
        if (attack.Stun > 0) results.Add("ogłuszenie");
        if (attack.CounterattackResistance > 0) results.Add("brak kontrataku w następnej turze");
        if (attack.Strengthen > 0) results.Add("obrażenia x2 w następnej turze");
        if (attack.Healing > 0) results.Add($"+{attack.Healing} PŻ");
        return string.Join(", ", results);
    }

    private static string GetPlayerDefense(Character character, Enemy enemy) =>
        $"Przeciwnik atakuje: {enemy.NextFightCard?.Attack.Description}" + Environment.NewLine +
        "Wybierz obronę:" + Environment.NewLine +
        string.Join(Environment.NewLine, character.Hand.Fights.Select(GetDefenseDescription));

    private static string GetDefenseDescription(FightCard card, int i) =>
        $"[{i}] {card.Defense.Name}: {card.Defense.Description} [{GetChances(card.Defense.Effectiveness, true)}]";

    private string? ResolveAction(int actionIndex, Character character, Enemy enemy)
    {
        var characterCard = character.Hand.Fights.Skip(actionIndex).FirstOrDefault();
        if (characterCard == null)
        {
            logger.LogInformation("Chosen action {index}, but it has only {cards} fight cards in hand!", actionIndex, character.Hand.FightsCount);
            return null;
        }

        var enemyCard = enemy.NextFightCard;
        if (enemyCard == null)
        {
            logger.LogError("Enemy has no fight cards in hand, but is not defeated yet!");
            return null;
        }

        logger.LogDebug("Player card: {card}", character.HasInitiative
            ? GetAttackDescription(characterCard, actionIndex)
            : GetDefenseDescription(characterCard, actionIndex));

        logger.LogDebug("Enemy card: {card}", enemy.HasInitiative
            ? GetAttackDescription(enemyCard, 0)
            : GetDefenseDescription(enemyCard, 0));

        character.Discard(characterCard, context.FightDeck);
        enemy.Discard(enemyCard, context.FightDeck);

        return character.HasInitiative
            ? ResolveAttack(character, characterCard, enemy, enemyCard)
            : ResolveAttack(enemy, enemyCard, character, characterCard);
    }

    private string? ResolveAttack(Character attacker, FightCard attackerCard, Character defender, FightCard defenderCard)
    {
        Enum.TryParse(attackerCard.Attack.TargetRaw, out TargetEnum target);
        var attackMultiplier = (attacker.IsStrengthened ? 2 : 1)
                               * GetWeaponMultiplier(attacker.Weapon, defender.GetArmorByTarget(target), attackerCard.Attack.Advantage);
        var healingMultiplier = attacker.IsStrengthened ? 2 : 1;
        var counterattackMultiplier = (attacker.CounterattackResistance ? 0 : 1)
                                      * GetWeaponMultiplier(defender.Weapon, defender.GetArmorByTarget(target), null);

        var outcome = attackerCard.Attack.GetOutcome(defenderCard.Defense, attackMultiplier,
            healingMultiplier, counterattackMultiplier, defender.IsStunned);
        switch (outcome)
        {
            case SuccessfulAttackOutcome successfulAttackOutcome:
                return ResolveSuccessfulAttack(attacker, defender, successfulAttackOutcome);
            case FailedAttackOutcome failedAttackOutcome:
                return ResolveFailedAttack(attacker, defender, failedAttackOutcome);
            default:
                logger.LogError("Unknown attack outcome type: {type}.", outcome.GetType().FullName);
                return null;
        }
    }

    private static double GetWeaponMultiplier(Weapon weapon, Equipment armor, Power? attackAdvantage) =>
        Math.Pow(2, (int)(weapon.Power + (attackAdvantage ?? Power.Zero) - armor.Power).Max);

    private string ResolveSuccessfulAttack(Character character, Character defender, SuccessfulAttackOutcome outcome)
    {
        defender.ApplyFailedDefense(outcome, context.FightDeck);
        outcome = character.ApplySuccessfulAttack(outcome);
        return GetSuccessfulAttackDescription(outcome);
    }

    private string ResolveFailedAttack(Character character, Character defender, FailedAttackOutcome outcome)
    {
        if (!outcome.IsInitiativeCaptured)
            return "Nie udało się przełamać obrony przeciwnika, jednak inicjatywa nadal jest po stronie atakującego.";

        outcome = defender.ApplySuccessfulDefense(outcome);
        outcome = character.ApplyFailedAttack(outcome, context.FightDeck);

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