using StarWarsCodingChallengeCommandLine.App.Services;

namespace StarWarsCodingChallengeCommandLine.App.Tests.Services;

public sealed class GreeterTests
{
    private readonly IGreeter _greeter = new Greeter();

    [Fact]
    public void Greet_WithNoName_ReturnsHelloWorld()
    {
        Assert.Equal("Hello, World!", _greeter.Greet());
    }

    [Theory]
    [InlineData("Chris",   "Hello, Chris!")]
    [InlineData("  Luke ", "Hello,   Luke !")]
    public void Greet_WithName_ReturnsPersonalisedGreeting(string name, string expected)
    {
        Assert.Equal(expected, _greeter.Greet(name));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Greet_WithBlankName_FallsBackToWorld(string? name)
    {
        Assert.Equal("Hello, World!", _greeter.Greet(name));
    }
}
