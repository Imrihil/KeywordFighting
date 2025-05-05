// See https://aka.ms/new-console-template for more information

using KeywordFighting;
using KeywordFighting.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;

Console.WriteLine("Hello, World!");

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
    Console.WriteLine("Canceling...");
    cts.Cancel();
    e.Cancel = true;
};

var builder = Host.CreateApplicationBuilder();

builder.Services
    .AddSerilog(configuration => configuration.ReadFrom.Configuration(builder.Configuration))
    .Configure<AppOptions>(builder.Configuration)
    .AddKeywordFightingInfrastructure();

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation(" =================== NEW GAME =================== ");

var appOptions = host.Services.GetRequiredService<IOptionsMonitor<AppOptions>>();
var appContext = host.Services.GetRequiredService<IAppContext>();
await appContext.LoadAsync(appOptions.CurrentValue.CloseCombatFilePath, 
    appOptions.CurrentValue.EquipmentFilePath, cts.Token);

Console.WriteLine("Gra rozpoczęta! Naciśnij ctrl+C żeby przerwać.");

var engine = host.Services.GetRequiredService<IGameEngine>();
string? action = null;
while (!engine.IsFinished)
{
    try
    {
        var result = await engine.ContinueAsync(action, cts.Token);
        if (result.IsSuccess)
        {
            Console.Clear();
            Console.WriteLine(result.Description);
            action = Console.ReadLine();
        }
        else if (result.Description != null)
        {
            Console.WriteLine(result.Description);
            action = Console.ReadLine();
        }
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "An unexpected error occurred!");
        Console.WriteLine("[Błąd] Wystąpił nieoczekiwany błąd, przepraszamy. Aby wyjaśnić sytuację, skontaktuj się z administratorem załączając plik logów.");
    }
}

var message = "Walka skończona. " + (engine.IsWon ? "Przeciwnik został pokonany!" : "Gracz został pokonany.");
logger.LogInformation(message);
Console.WriteLine(message);