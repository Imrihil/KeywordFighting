using KeywordFighting;
using KeywordFighting.Configuration;
using KeywordFighting.WebAssembly.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;

Console.WriteLine("Ładowanie...");

var builder = Host.CreateApplicationBuilder();

builder.Services
    .AddSerilog(configuration => configuration.ReadFrom.Configuration(builder.Configuration))
    .Configure<AppOptions>(builder.Configuration)
    .AddKeywordFightingApplication()
    .AddKeywordFightingInfrastructure()
    .AddCancellationTokenSourceProvider();

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation(" =================== NEW GAME =================== ");

var cts = host.Services.GetRequiredService<ICancellationTokenSource>();
Console.CancelKeyPress += (_, args) =>
{
    const string? message = "Anulowanie...";
    logger.LogInformation(message);
    Console.WriteLine(message);
    cts.Cancel();
    args.Cancel = true;
};

var appOptions = host.Services.GetRequiredService<IOptionsMonitor<AppOptions>>();
var appContext = host.Services.GetRequiredService<IAppContext>();
await appContext.LoadAsync(appOptions.CurrentValue.CloseCombatFilePath,
    appOptions.CurrentValue.EquipmentFilePath, cts.Token);

Console.WriteLine("Gra rozpoczęta! Naciśnij ctrl+C żeby przerwać.");

var nextGame = true;
while (nextGame)
{
    cts.Reset();

    await using var scope = host.Services.CreateAsyncScope();

    var gameSetupEngine = scope.ServiceProvider.GetRequiredService<IGameSetupEngine>();
    await RunEngineLoop(gameSetupEngine, cts.Token);

    var gameEngine = scope.ServiceProvider.GetRequiredService<IGameEngine>();
    await RunEngineLoop(gameEngine, cts.Token);

    var message = (cts.Token.IsCancellationRequested ? "Gra przerwana. " : "")
        + "Czy chcesz zagrać ponownie? [y/n]";
    logger.LogInformation(message);
    Console.WriteLine(message);
    if (!ConsoleReadLineUntilBinaryDecision())
        nextGame = false;
}

Console.WriteLine("Gra skończona. Do zobaczenia później!");

return;

bool ConsoleReadLineUntilBinaryDecision()
{
    string? action;
    do
    {
        action = Console.ReadLine();
    } while (string.IsNullOrWhiteSpace(action)
             || !(action.ToLower().StartsWith("t") || action.ToLower().StartsWith("y") || action.StartsWith("1")
                  || action.ToLower().StartsWith("n") || action.StartsWith("0")));

    return action.ToLower().StartsWith("t") || action.ToLower().StartsWith("y") || action.StartsWith("1");
}

async Task RunEngineLoop(IEngine gameEngine, CancellationToken cancellationToken)
{
    string? action = null;
    while (!gameEngine.IsFinished && !cancellationToken.IsCancellationRequested)
    {
        try
        {
            var result = await gameEngine.ContinueAsync(action, cancellationToken);
            if (result.IsSuccess)
                Console.Clear();

            if (result.Description != null)
                Console.WriteLine(result.Description);

            if (!gameEngine.IsFinished && !cancellationToken.IsCancellationRequested)
                action = Console.ReadLine();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "An unexpected error occurred!");
            Console.WriteLine(
                "[Błąd] Wystąpił nieoczekiwany błąd, przepraszamy. Aby wyjaśnić sytuację, skontaktuj się z administratorem załączając plik logów.");
        }
    }
}
