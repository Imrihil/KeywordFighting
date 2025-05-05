using CsvHelper;
using CsvHelper.Configuration;
using KeywordFighting.Model;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace KeywordFighting;

internal class AppContext(ILogger<AppContext> logger) : IAppContext
{
    public FightCardDeck FightDeck { get; private set; } = new([]);
    public List<Equipment> Equipments { get; } = new();
    public Character Character { get; } = new("Player");
    public Enemy Enemy { get; } = new("Enemy");

    public async Task LoadAsync(string path, CancellationToken cancellationToken)
    {
        logger.LogDebug("Loading context from {path}.", path);

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        csv.Context.RegisterClassMap<FightCardMap>();
        var records = csv.GetRecords<FightCard>();

        FightDeck = new FightCardDeck(records);

        logger.LogDebug("Loaded {count} cards.", FightDeck.Size);
    }

    private sealed class FightCardMap : ClassMap<FightCard>
    {
        public FightCardMap()
        {
            Map(m => m.Attack.Name).Name("atak");
            Map(m => m.Attack.Description).Name("opis ataku");
            Map(m => m.Attack.Effectiveness.Block).Name("atak: blok");
            Map(m => m.Attack.Effectiveness.Repulse).Name("atak: zbicie");
            Map(m => m.Attack.Effectiveness.Dodge).Name("atak: unik");
            Map(m => m.Attack.Effectiveness.Capture).Name("atak: związanie");
            Map(m => m.Attack.Effectiveness.Counterattack).Name("atak: kontra");
            Map(m => m.Attack.HitDescription).Name("efekt trafienia");
            Map(m => m.Attack.TargetRaw).Name("miejsce trafienia");
            Map(m => m.Attack.Damage).Name("rany");
            Map(m => m.Attack.Stun).Name("ogłuszenie");
            Map(m => m.Attack.CounterattackResistance).Name("odporność na kontratak");
            Map(m => m.Attack.Strengthen).Name("wzmocnienie x2");
            Map(m => m.Attack.Healing).Name("leczenie");
            Map(m => m.Defense.Name).Name("obrona");
            Map(m => m.Defense.Description).Name("opis obrony");
            Map(m => m.Defense.Effectiveness.Block).Name("obrona: blok");
            Map(m => m.Defense.Effectiveness.Repulse).Name("obrona: zbicie");
            Map(m => m.Defense.Effectiveness.Dodge).Name("obrona: unik");
            Map(m => m.Defense.Effectiveness.Capture).Name("obrona: związanie");
            Map(m => m.Defense.Effectiveness.Counterattack).Name("obrona: kontra");
        }
    }
}