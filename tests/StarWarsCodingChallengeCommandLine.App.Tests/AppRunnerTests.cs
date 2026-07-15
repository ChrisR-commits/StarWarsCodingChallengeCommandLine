using Microsoft.Extensions.Logging.Abstractions;
using StarWarsCodingChallengeCommandLine.App;
using StarWarsCodingChallengeCommandLine.App.Services;

namespace StarWarsCodingChallengeCommandLine.App.Tests;

public sealed class AppRunnerTests
{
    private static AppRunner CreateRunner() =>
        new(new Greeter(), NullLogger<AppRunner>.Instance);

    [Fact]
    public async Task RunAsync_WritesGreetingAndServiceInfo()
    {
        var runner = CreateRunner();
        using var output = new StringWriter();

        var exitCode = await runner.RunAsync([], output);

        var text = output.ToString();
        Assert.Equal(0, exitCode);
        Assert.Contains("Hello, World!", text);
        Assert.Contains("StarWarsCodingChallengeCommandLine.App", text);
    }

    [Fact]
    public async Task RunAsync_UsesFirstArgumentAsName()
    {
        var runner = CreateRunner();
        using var output = new StringWriter();

        await runner.RunAsync(["Chris"], output);

        Assert.Contains("Hello, Chris!", output.ToString());
    }
}
