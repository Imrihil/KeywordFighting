using KeywordFighting.Model;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace KeywordFighting;
internal class GameEngine(IGameContext context, ILogger<GameEngine> logger) : Engine, IGameEngine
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
            const string? message = "Walka anulowana.";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        if (!context.Character.HasInitiative && !context.Enemy.HasInitiative)
            RandomizeInitiative();

        if (action == null)
        {
            if (_isInitialized)
            {
                logger.LogInformation("Null action after initialization occurred.");
                await Task.Delay(100, CancellationToken.None);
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
        + (character.Shield != Shield.Default && character.Shield != null ? ", " + GetDescription(character.Shield) : "")
        + (character.Armor != Armor.Default ? ", " + GetDescription(character.Armor) : "")
        + (character.Helmet != Helmet.Default ? ", " + GetDescription(character.Helmet) : "")
        + (character.Bracers != Bracers.Default ? ", " + GetDescription(character.Bracers) : "")
        + (character.Greaves != Greaves.Default ? ", " + GetDescription(character.Greaves) : "");

    private static string GetDescription(Character character) =>
        (character.HasInitiative ? "=> " : "   ") +
        $"{character.Name}, {character.Health}"
        + $"/{character.FullHandSize} PŻ"
        + (character.IsStunned ? ", ogłuszony" : "")
        + (character.CounterattackResistance > 0 ? ", odporny na kontratak" : "")
        + (character.Strengthened > 0 ? ", obrażenia x2" : "");

    private string GetIntroduction() =>
        "Razem z przeciwnikiem powoli zbliżacie się do siebie, krążąc wokół placu, na którym się znaleźliście. Naprzemiennie wznosicie i opuszczacie Wasze bronie. Mierzycie się czujnym spojrzeniem."
        + (context.Character.HasInitiative
            ? " W końcu zbliżacie się na dostatecznie małą odległość, by przypuścić atak. Wykorzystujesz moment, który daje najwięcej możliwości i nacierasz na wroga."
            : " Nie musisz długo czekać na rozwój sytuacji. Przeciwnik natychmiast do Ciebie doskakuje.");

    private string GetActionDescription() => context.Character.HasInitiative
        ? GetPlayerAttack(context.Character, context.Enemy) : GetPlayerDefense(context.Character, context.Enemy);

    private string GetPlayerAttack(Character character, Enemy enemy) =>
        "Wybierz atak:" + Environment.NewLine +
        string.Join(Environment.NewLine, character.Hand.Fights.Select((card, i) => GetAttackDescription(card, i, character, enemy)));

    private string GetAttackDescription(FightCard card, int i, Character attacker, Character defender) =>
        $"{GetAttackDescription(card, i)} [x{attacker.Weapon.GetMultiplier(card.Attack.Advantage, defender.GetArmorByTarget(card.Attack.Target))}]";

    private static string GetAttackDescription(FightCard card, int i)
    {
        var advantages = card.Attack.Advantage.Advantages.Select(GetDescription).ToArray();
        return $"[{i}] {card.Attack.Name}: {card.Attack.Description} ({card.Attack.TargetRaw}"
               + (advantages.Length > 0 ? $", {string.Join("/", advantages)}" : "")
               + $" [{GetChances(card.Attack.Effectiveness)}]: {GetResults(card.Attack)})";
    }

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

        //logger.LogTrace(JsonSerializer.Serialize(context, SerializationConstants.Options));

        character.Discard(characterCard, context.FightDeck);
        enemy.Discard(enemyCard, context.FightDeck);

        var outcome = character.HasInitiative
            ? characterCard.Attack.GetOutcome(character, enemy, enemyCard.Defense)
            : enemyCard.Attack.GetOutcome(enemy, character, characterCard.Defense);

        logger.LogDebug("{outcome}", outcome);

        return outcome.ApplyResults(context.FightDeck);
    }
}