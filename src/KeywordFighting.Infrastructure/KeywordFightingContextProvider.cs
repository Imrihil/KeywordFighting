using CsvHelper;
using CsvHelper.Configuration;
using KeywordFighting.Configuration;
using KeywordFighting.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KeywordFighting;
internal class KeywordFightingContextProvider(IOptionsMonitor<AppOptions> options, ILogger<KeywordFightingContextProvider> logger)
    : IKeywordFightingContextProvider
{
    public KeywordFightingContext Get() => _lazyContext.Value;
    private readonly Lazy<KeywordFightingContext> _lazyContext = new(() => Load(options, logger));

    private static KeywordFightingContext Load(IOptionsMonitor<AppOptions> options, ILogger<KeywordFightingContextProvider> logger)
    {
        logger.LogDebug("Loading fight cards from {path}...", options.CurrentValue.CloseCombatFilePath);
        var fightCards = LoadCards<FightCard, FightCardMap>(options.CurrentValue.CloseCombatFilePath).ToList();
        logger.LogDebug("Loaded {count} fight cards.", fightCards.Count);

        logger.LogDebug("Loading equipment from {path}...", options.CurrentValue.EquipmentFilePath);
        var equipments = LoadCards<Equipment, EquipmentMap>(options.CurrentValue.EquipmentFilePath).Select(CastEquipment).ToList();
        logger.LogDebug("Loaded {count} equipment cards.", equipments.Count);

        return new KeywordFightingContext(fightCards, equipments);
    }

    private static Equipment CastEquipment(Equipment equipment) => equipment.TypeRaw.ToLower() switch
    {
        Weapon.TypeName => new Weapon(equipment.Name, equipment.Hands, equipment.Power, equipment.Cost),
        Shield.TypeName => new Shield(equipment.Name, equipment.Power, equipment.Cost),
        Helmet.TypeName => new Helmet(equipment.Name, equipment.Power, equipment.Cost),
        Armor.TypeName => new Armor(equipment.Name, equipment.Power, equipment.Cost),
        Bracers.TypeName => new Bracers(equipment.Name, equipment.Power, equipment.Cost),
        Greaves.TypeName => new Greaves(equipment.Name, equipment.Power, equipment.Cost),
        _ => equipment
    };

    private static T[] LoadCards<T, TMap>(string path)
        where TMap : ClassMap
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            ShouldSkipRecord = args => args.Row.Parser.Record?.All(string.IsNullOrEmpty) ?? false
        };
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);

        csv.Context.RegisterClassMap<TMap>();
        return csv.GetRecords<T>().ToArray();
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
            Map(m => m.Attack.Advantage.Bludgeoning).Name("miażdżone");
            Map(m => m.Attack.Advantage.Piercing).Name("kłute");
            Map(m => m.Attack.Advantage.Slashing).Name("sieczne");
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

    private sealed class EquipmentMap : ClassMap<Equipment>
    {
        public EquipmentMap()
        {
            Map(m => m.TypeRaw).Name("typ");
            Map(m => m.Name).Name("nazwa");
            Map(m => m.Hands).Name("ręce");
            Map(m => m.Power.Bludgeoning).Name("miażdżone");
            Map(m => m.Power.Piercing).Name("kłute");
            Map(m => m.Power.Slashing).Name("sieczne");
            Map(m => m.Power.Counterattack).Name("kontra");
            Map(m => m.Cost).Name("koszt");
        }
    }
}