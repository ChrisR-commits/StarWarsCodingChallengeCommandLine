namespace StarWarsCodingChallengeCommandLine.App.Services;

internal sealed class Greeter : IGreeter
{
    public string Greet(string? name = null)
    {
        var target = string.IsNullOrWhiteSpace(name) ? "World" : name;
        return $"Hello, {target}!";
    }
}
