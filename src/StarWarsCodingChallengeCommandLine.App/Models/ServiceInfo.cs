namespace StarWarsCodingChallengeCommandLine.App.Models;

/// <summary>
/// Simple POCO the app writes to the console at startup.
/// Delete or replace when you add real domain models.
/// </summary>
public sealed record ServiceInfo(string Name, string Version, DateTimeOffset TimestampUtc);
