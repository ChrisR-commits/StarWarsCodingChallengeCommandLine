using Microsoft.Extensions.Logging;
using StarWarsCodingChallengeCommandLine.App.Models;
using StarWarsCodingChallengeCommandLine.App.Services;

namespace StarWarsCodingChallengeCommandLine.App;

/// <summary>
/// Root entry point invoked from <c>Program.cs</c>.
/// Kept as its own class so it can be constructed by DI and unit tested directly.
/// </summary>
public sealed class AppRunner
{
    private readonly IGreeter _greeter;
    private readonly ILogger<AppRunner> _logger;

    public AppRunner(IGreeter greeter, ILogger<AppRunner> logger)
    {
        _greeter = greeter;
        _logger = logger;
    }

    public Task<int> RunAsync(string[] args, TextWriter output, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("AppRunner starting with {ArgCount} args", args.Length);

        var name = args.Length > 0 ? args[0] : null;
        output.WriteLine(_greeter.Greet(name));

        var info = new ServiceInfo(
            Name: "StarWarsCodingChallengeCommandLine.App",
            Version: "1.0.0",
            TimestampUtc: DateTimeOffset.UtcNow);
        output.WriteLine($"[{info.Name} v{info.Version}] {info.TimestampUtc:O}");

        return Task.FromResult(0);
    }
}
