using Microsoft.Extensions.DependencyInjection;
using Test.Cli.Commands;
using Test.Cli.Services;

namespace Test.Cli;

/// <summary>
/// Extension methods for registering TestCli services with DI.
/// </summary>
public static class ServiceRegistration
{
    /// <summary>
    /// Registers all TestCli services with the dependency injection container.
    /// </summary>
    public static IServiceCollection AddTestCliServices(this IServiceCollection services)
    {
        services.AddSingleton<IProjectDetector, ProjectDetector>();
        services.AddSingleton<ISkillInstaller, SkillInstaller>();
        services.AddSingleton<InstallCommandHandler>();
        return services;
    }
}
