using Microsoft.Extensions.DependencyInjection;
using StarWarsCodingChallengeCommandLine.App.Services;

namespace StarWarsCodingChallengeCommandLine.App.Extensions;

/// <summary>
/// Central place to wire up application services.
/// Add DI registrations here to keep <c>Program.cs</c> tidy.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IGreeter, Greeter>();
        services.AddSingleton<AppRunner>();

        // Register additional application services here, e.g.:
        // services.AddSingleton<IMyService, MyService>();
        // services.AddHttpClient<IExternalApiClient, ExternalApiClient>();

        return services;
    }
}
