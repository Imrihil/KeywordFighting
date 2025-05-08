using KeywordFighting.Model;
using Microsoft.Extensions.Logging;

namespace KeywordFighting;
internal class GameEngine(IGameContext context, ILogger<GameEngine> logger) : IGameEngine
{
    public bool IsWon { get; set; }
    public bool IsFinished { get; private set; }
    public string? LastAction { get; private set; }
    public string? NextAction { get; private set; }
    public string[] AvailableActions { get; private set; } = ["Initialize"];
    public async Task DoActionAsync(int index, CancellationToken cancellationToken)
    {
        if (IsFinished)
            return;

        if (cancellationToken.IsCancellationRequested)
        {
            LastAction = "Walka anulowana";
            IsFinished = true;
            return;
        }

        FixInitiative();

        if (LastAction == null)
        {
            LastAction = GetIntroduction();
        }
        else
        {
            logger.LogDebug("Action index: {index}", index);
            var lastAction = ResolveAction(index, context.Character, context.Enemy);
            if (lastAction == null)
            {
                logger.LogWarning("[Błąd] Akcja nieprawidłowa, spróbuj jeszcze raz!");
                return;
            }

            LastAction = lastAction;
        }

        DrawCards();
        UpdateNextAction();
        logger.LogInformation(
            "Last = {last}, Next = {next}, Available = [{available}]",
            LastAction, NextAction, string.Join(", ", AvailableActions.Select((availableAction, i) => $"{i}: {availableAction}")));
    }

    private void FixInitiative()
    {
        if (context.Character.HasInitiative != context.Enemy.HasInitiative)
            return;

        switch (Random.Shared.Next(2))
        {
            case 0:
                logger.LogDebug("Character has initiative.");
                context.Character.HasInitiative = true;
                context.Enemy.HasInitiative = false;
                break;
            case 1:
                logger.LogDebug("Enemy has initiative.");
                context.Character.HasInitiative = false;
                context.Enemy.HasInitiative = true;
                break;
        }
    }

    private string GetIntroduction() =>
        "Razem z przeciwnikiem powoli zbliżacie się do siebie, krążąc wokół placu, na którym się znaleźliście. Naprzemiennie wznosicie i opuszczacie Wasze bronie. Mierzycie się czujnym spojrzeniem."
        + (context.Character.HasInitiative
            ? " W końcu zbliżacie się na dostatecznie małą odległość, by przypuścić atak. Wykorzystujesz moment, który daje najwięcej możliwości i nacierasz na wroga."
            : " Nie musisz długo czekać na rozwój sytuacji. Przeciwnik natychmiast do Ciebie doskakuje.");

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

        character.Discard(characterCard, context.FightDeck);
        enemy.Discard(enemyCard, context.FightDeck);

        var outcome = character.HasInitiative
            ? characterCard.Attack.GetOutcome(character, enemy, enemyCard.Defense)
            : enemyCard.Attack.GetOutcome(enemy, character, characterCard.Defense);

        logger.LogDebug("{outcome}", outcome);

        return outcome.ApplyResults(context.FightDeck);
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

    private void UpdateNextAction()
    {
        if (!context.Character.IsConscious)
        {
            IsFinished = true;
            NextAction = "Walka skończona. Postać jest nieprzytomna!";
            AvailableActions = [];
            return;
        }

        if (!context.Enemy.IsConscious)
        {
            IsFinished = true;
            IsWon = true;
            NextAction = "Walka skończona. Przeciwnik został pokonany!";
            AvailableActions = [];
            return;
        }

        if (context.Character.HasInitiative)
        {
            NextAction = "Wybierz atak:";
            AvailableActions = context.Character.Hand.Fights.Select(card => card.Attack.GetDescription(context.Character, context.Enemy)).ToArray();
        }
        else
        {
            NextAction = $"Przeciwnik atakuje: {context.Enemy.NextFightCard?.Attack.Description}" + Environment.NewLine + "Wybierz obronę:";
            AvailableActions = context.Character.Hand.Fights.Select(card => card.Defense.GetDescription()).ToArray();
        }
    }
}