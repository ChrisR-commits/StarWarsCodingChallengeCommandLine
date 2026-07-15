namespace StarWarsCodingChallengeCommandLine.App.Services;

/// <summary>
/// Trivial service that produces a greeting. Exists purely to show the
/// interface-registration-injection pattern; replace with real services.
/// </summary>
public interface IGreeter
{
    string Greet(string? name = null);
}
