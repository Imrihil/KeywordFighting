using KeywordFighting.Model;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace KeywordFighting.Configuration;
internal class KeywordFightingContextProvider(HttpClient client, IOptionsMonitor<AppOptions> options)
    : IKeywordFightingContextProvider
{
    public KeywordFightingContext Context => _lazyContext.Value;
    private readonly Lazy<KeywordFightingContext> _lazyContext = new(() => Load(client, options));

    private static KeywordFightingContext Load(HttpClient client, IOptionsMonitor<AppOptions> options)
    {
        var context = client.GetFromJsonAsync<KeywordFightingContext>(options.CurrentValue.ContextPath).Result
                                     ?? new KeywordFightingContext([], []);
        return context with { Equipments = context.Equipments.Select(equipment => equipment.Cast()).ToArray() };
    }
}