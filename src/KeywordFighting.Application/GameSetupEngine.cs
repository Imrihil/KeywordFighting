using KeywordFighting.Model;
using Microsoft.Extensions.Logging;

namespace KeywordFighting;
internal class GameSetupEngine(IAppContext appContext, IGameContext gameContext, ILogger<GameSetupEngine> logger) : IGameSetupEngine
{
    public bool IsFinished { get; private set; }
    public string? LastAction { get; private set; }
    public string? NextAction { get; private set; }
    public string[] AvailableActions { get; private set; } = ["Initialize"];

    private readonly bool _isInitialized;
    private double? _characterGold;
    private double? _enemyGold;
    private readonly List<List<Equipment>> _characterEquipmentProposition = [];
    private List<Equipment>? _enemyEquipment;

    public async Task DoActionAsync(int index, CancellationToken cancellationToken)
    {
        if (IsFinished)
            return;

        if (cancellationToken.IsCancellationRequested)
        {
            LastAction = "Przygotowanie anulowane.";
            IsFinished = true;
            return;
        }

        if (LastAction == null)
        {
            LastAction = "Witaj wojowniku!";
            NextAction = "Zanim rozpoczniesz swoją niezapomnianą przygodę, wybierz swój ekwipunek! Jaka jest Twoja zamożność?";
            AvailableActions = [
                "Walka bez ekwipunku",
                "Chłop: 6 sztuk złota",
                "Mieszczanin: 12 sztuk złota",
                "Doświadczony wojownik: 25 sztuk złota",
                "Bogaty rycerz: 50 sztuk złota",
                "Magnata: 100 sztuk złota"
            ];
        }
        else
        {
            if (_characterGold == null)
            {
                _characterGold = index == 0 ? 0 : 25d * Math.Pow(2, index - 3);
                if (_characterGold > 0)
                {
                    LastAction = $"Posiadasz {_characterGold:F1} sztuk złota.";
                    NextAction = "Jak trudna ma być dla Ciebie walka?";
                    AvailableActions = [
                        "trening ze słabszym przeciwnikiem o klasę",
                        "łatwa",
                        "wyrównana",
                        "wymagająca",
                        "wyzwanie z przeciwnikiem silniejszym o klasę"];
                }
                else
                {
                    IsFinished = true;
                    LastAction = "Nie posiadasz złota. Walka odbędzie się bez broni.";
                    NextAction = null;
                    AvailableActions = [];
                }
            }
            else if (_enemyGold == null || _enemyEquipment == null)
            {
                _enemyGold = _characterGold.Value * Math.Pow(2, (double)index / 2 - 1);
                _enemyEquipment = GenerateEquipment(_enemyGold.Value).OrderBy(equipment => equipment.Type).ToList();
                for (var i = 0; i < 4; i++)
                    _characterEquipmentProposition.Add(GenerateEquipment(_characterGold.Value).OrderBy(equipment => equipment.Type).ToList());

                LastAction = $"Przeciwnik posiada {GetDescription(_enemyEquipment)} warte {GetCost(_enemyEquipment):F1} sztuk złota.";
                NextAction = "W który zestaw ekwipunku chcesz się wyposażyć?";
                AvailableActions = _characterEquipmentProposition.Select(list => $"{GetDescription(list)} warte {GetCost(list):F1} sztuk złota.").ToArray();
            }
            else
            {
                gameContext.Character.Equip(_characterEquipmentProposition[index]);
                gameContext.Enemy.Equip(_enemyEquipment);

                IsFinished = true;
                LastAction = $"Gracz posiada {GetDescription(_characterEquipmentProposition[index])} warte {GetCost(_characterEquipmentProposition[index]):F1} sztuk złota."
                    + Environment.NewLine + $"Przeciwnik posiada {GetDescription(_enemyEquipment)} warte {GetCost(_enemyEquipment):F1} sztuk złota.";
                NextAction = null;
                AvailableActions = [];
            }
        }

        logger.LogInformation(
            "Last = {last}, Next = {next}, Available = [{available}]",
            LastAction, NextAction, string.Join(", ", AvailableActions.Select((availableAction, i) => $"{i}: {availableAction}")));
    }

    private IEnumerable<Equipment> GenerateEquipment(double gold)
    {
        Equipment? equipment = GetRandom<Weapon>(gold);
        if (equipment != null)
        {
            gold -= equipment.Cost;
            yield return equipment;
        }

        var array = Enumerable.Range(0, 4 + 2 - (equipment?.Hands ?? 1)).ToArray();
        Random.Shared.Shuffle(array);

        foreach (var number in array[..^1])
        {
            equipment = GetRandom(gold, number);
            if (equipment != null)
            {
                gold -= equipment.Cost;
                yield return equipment;
            }
        }

        equipment = GetBest(gold, array[^1]);
        if (equipment != null)
            yield return equipment;
    }

    private Equipment? GetRandom(double gold, int number) => number switch
    {
        0 => GetRandom<Armor>(gold),
        1 => GetRandom<Helmet>(gold),
        2 => GetRandom<Bracers>(gold),
        3 => GetRandom<Greaves>(gold),
        4 => GetRandom<Shield>(gold),
        _ => null
    };

    private Equipment? GetBest(double gold, int number) => number switch
    {
        0 => GetBest<Armor>(gold),
        1 => GetBest<Helmet>(gold),
        2 => GetBest<Bracers>(gold),
        3 => GetBest<Greaves>(gold),
        4 => GetBest<Shield>(gold),
        _ => null
    };

    private T? GetRandom<T>(double maxCost)
        where T : Equipment
    {
        var affordable = appContext.GetEquipment<T>().Where(equipment => equipment.Cost > 0 && equipment.Cost <= maxCost).ToArray();
        return affordable.Skip(Random.Shared.Next(0, affordable.Length)).FirstOrDefault();
    }

    private T? GetBest<T>(double maxCost)
        where T : Equipment =>
        appContext.GetEquipment<T>().Where(equipment => equipment.Cost > 0 && equipment.Cost <= maxCost)
            .MaxBy(equipment => equipment.Cost);

    private string GetDescription(List<Equipment> equipments) =>
        string.Join(", ", equipments.Select(equipment => equipment.GetDescription()));

    private double GetCost(List<Equipment> equipments) =>
        equipments.Sum(equipment => equipment.Cost);
}