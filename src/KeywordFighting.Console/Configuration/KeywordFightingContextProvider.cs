using KeywordFighting.Model;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace KeywordFighting.Configuration;
internal class KeywordFightingContextProvider(IOptionsMonitor<AppOptions> options)
    : IKeywordFightingContextProvider
{
    public KeywordFightingContext Context => _lazyContext.Value;
    private readonly Lazy<KeywordFightingContext> _lazyContext = new(() => Load(options));

    private static KeywordFightingContext Load(IOptionsMonitor<AppOptions> options)
    {
        var text = File.ReadAllText(options.CurrentValue.ContextPath);
        var context = JsonSerializer.Deserialize<KeywordFightingContext>(text) ?? new KeywordFightingContext([], []);
        return context with { Equipments = context.Equipments.Select(equipment => equipment.Cast()).ToArray() };
    }
}