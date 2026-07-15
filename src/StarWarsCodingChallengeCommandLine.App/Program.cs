using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StarWarsCodingChallengeCommandLine.App;
using StarWarsCodingChallengeCommandLine.App.Extensions;

// -------------------------------------------------------------------
// Host / dependency injection bootstrap
// -------------------------------------------------------------------
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplicationServices();

using var host = builder.Build();

// -------------------------------------------------------------------
// Run the application
// -------------------------------------------------------------------
var runner = host.Services.GetRequiredService<AppRunner>();
return await runner.RunAsync(args, Console.Out);

// Exposed so the test project can reference Program (e.g. for future integration tests).
public partial class Program;
