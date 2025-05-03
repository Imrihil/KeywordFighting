// See https://aka.ms/new-console-template for more information

using KeywordFighting;
using KeywordFighting.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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

var appOptions = host.Services.GetRequiredService<IOptionsMonitor<AppOptions>>();
var appContext = host.Services.GetRequiredService<IAppContext>();
await appContext.LoadAsync(appOptions.CurrentValue.CloseCombatFilePath, cts.Token);

Console.WriteLine("App started! Press ctrl+C to abort.");

var engine = host.Services.GetRequiredService<IGameEngine>();
string? action = null;
while (!engine.IsFinished)
{
    var description = await engine.ContinueAsync(action, cts.Token);
    Console.WriteLine(description);
    action = Console.ReadLine();
}

Console.WriteLine("App finished!");