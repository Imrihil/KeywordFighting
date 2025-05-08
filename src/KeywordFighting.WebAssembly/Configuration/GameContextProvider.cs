using KeywordFighting.Model;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace KeywordFighting.Configuration;
internal class GameContextProvider(HttpClient client, IOptionsMonitor<AppOptions> options)
    : IGameContextProvider
{
    public async Task<IGameContext> CreateAsync(CancellationToken cancellationToken)
    {
        _context ??= await LoadAsync(cancellationToken);
        return new GameContext(_context ?? new KeywordFightingContext([], []));
    }

    private KeywordFightingContext? _context;

    private async Task<KeywordFightingContext?> LoadAsync(CancellationToken cancellationToken)
    {
        var context = await client.GetFromJsonAsync<KeywordFightingContext>(options.CurrentValue.ContextPath, cancellationToken);
        if (context == null)
            return null;

        return context with
        {
            Equipments = context.Equipments
                .Select(equipment => equipment.Cast())
                .ToArray()
        };
    }
}