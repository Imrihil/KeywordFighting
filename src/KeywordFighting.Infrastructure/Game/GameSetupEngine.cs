using KeywordFighting.Model;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KeywordFighting.Game;

class GameSetupEngine(IAppContext appContext, IGameContext gameContext, ILogger<GameSetupEngine> logger) : Engine, IGameSetupEngine
{
    public bool IsFinished { get; private set; }

    private bool _isInitialized;
    private double? _characterGold;
    private double? _enemyGold;
    private readonly List<List<Equipment>> _characterEquipmentProposition = [];
    private List<Equipment>? _enemyEquipment;

    public async Task<ActionResult> ContinueAsync(string? action, CancellationToken cancellationToken)
    {
        if (IsFinished)
        {
            const string message = "Przygotowanie skończone. Możesz rozpocząć walkę!";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            IsFinished = true;
            const string? message = "Przygotowanie anulowane.";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        if (action == null)
        {
            if (_isInitialized)
            {
                logger.LogInformation("Null action after initialization occurred.");
                await Task.Delay(100, CancellationToken.None);
                return new ActionResult(false, null);
            }

            _isInitialized = true;
            var message = "Witaj wojowniku! Zanim rozpoczniesz swoją niezapomnianą przygodę, wybierz swój ekwipunek! Ile jest wart sztuk złota?"
                          + Environment.NewLine + "  Chłop będzie posiadał wyposażenie warte nie więcej niż 6 sztuk złota,"
                          + Environment.NewLine + "  mieszczanin około 12 sztuk złota,"
                          + Environment.NewLine + "  zaprawiony w boju, doświadczony wojownik 25 sztuk złota,"
                          + Environment.NewLine + "  bogaty rycerz 50 sztuk złota,"
                          + Environment.NewLine + "  zaś król nawet do 100 sztuk złota.";
            logger.LogInformation(message);
            return new ActionResult(true, message);
        }

        var actionIndex = GetIndex(action);
        if (actionIndex == null)
        {
            const string message = "[Błąd] Akcja nieprawidłowa. Podaj numer wybranej akcji!";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }

        if (_characterGold == null)
        {
            _characterGold = actionIndex;
            if (_characterGold > 0)
            {
                var message = $"Posiadasz {_characterGold} sztuk złota."
                              + Environment.NewLine + "Jak trudna ma być dla Ciebie walka?"
                              + Environment.NewLine + "[0] trening z dużo słabszym przeciwnikiem."
                              + Environment.NewLine + "[1] łatwa."
                              + Environment.NewLine + "[2] wyrównana."
                              + Environment.NewLine + "[3] wymagająca."
                              + Environment.NewLine + "[4] niemalże niemożliwa do wygrania.";
                logger.LogInformation(message);
                return new ActionResult(true, message);
            }
            else
            {
                IsFinished = true;
                const string message = "Nie posiadasz złota. Walka odbędzie się bez broni.";
                logger.LogInformation(message);
                return new ActionResult(true, message);
            }
        }

        if (_enemyGold == null || _enemyEquipment == null)
        {
            if (actionIndex is >= 0 and <= 4)
            {
                _enemyGold = _characterGold.Value * Math.Pow(2, (double)actionIndex.Value / 2 - 1);
                _enemyEquipment = GenerateEquipment(_enemyGold.Value).ToList();
                for (var i = 0; i < 4; i++)
                    _characterEquipmentProposition.Add(GenerateEquipment(_characterGold.Value).ToList());

                var message = $"Przeciwnik posiada {GetDescription(_enemyEquipment)} warte {GetCost(_enemyEquipment):F1} sztuk złota."
                              + Environment.NewLine + "W który zestaw ekwipunku chcesz się wyposażyć?"
                              + Environment.NewLine + string.Join(Environment.NewLine, _characterEquipmentProposition.Select((list, i) =>
                                  $"[{i}] {GetDescription(list)} warte {GetCost(list):F1} sztuk złota."));
                return new ActionResult(true, message);
            }
            else
            {
                const string message = "[Błąd] Nieprawidłowy wybór. Wybierz akcję podając jej numer od 0 do 4.";
                logger.LogInformation(message);
                return new ActionResult(false, message);
            }
        }

        if (actionIndex is >= 0 and <= 3)
        {
            gameContext.Enemy.Equip(_characterEquipmentProposition[actionIndex.Value]);
            gameContext.Character.Equip(_enemyEquipment);

            IsFinished = true;
            var message = "Wyposażenie wybrane. Jesteś gotowy do walki!";
            return new ActionResult(true, message);
        }
        else
        {
            var message = $"[Błąd] Nieprawidłowy wybór. Wybierz akcję podając jej numer od 0 do {_characterEquipmentProposition.Count - 1}.";
            logger.LogInformation(message);
            return new ActionResult(false, message);
        }
    }

    private string GetDescription(List<Equipment> equipments) =>
        string.Join(", ", equipments.Select(GetDescription));

    private double GetCost(List<Equipment> equipments) =>
        equipments.Sum(equipment => equipment.Cost);

    private IEnumerable<Equipment> GenerateEquipment(double gold)
    {
        Equipment? equipment = GetRandom<Weapon>(gold);
        if (equipment != null)
        {
            gold -= equipment.Cost;
            yield return equipment;
        }

        var array = Enumerable.Range(0, 4 + (equipment?.Hands == 2 && Random.Shared.Next(0, 2) == 0 ? 1 : 0)).ToArray();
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
}