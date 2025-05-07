using KeywordFighting.Configuration;
using KeywordFighting.WebAssembly;
using KeywordFighting.WebAssembly.Configuration;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Serilog;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddSerilog(configuration => configuration.ReadFrom.Configuration(builder.Configuration))
    .Configure<AppOptions>(builder.Configuration)
    .AddKeywordFightingApplication()
    .AddKeywordFightingInfrastructure()
    .AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
