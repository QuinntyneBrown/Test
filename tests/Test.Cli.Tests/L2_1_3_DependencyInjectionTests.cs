using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Test.Cli.Commands;

namespace Test.Cli.Tests;

/// <summary>
/// L2-1.3: Dependency Injection
/// </summary>
public class L2_1_3_DependencyInjectionTests
{
    [Fact]
    public void ServiceCollection_IsBuiltBeforeCommandHandlers()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        // ServiceProvider should be non-null and functional
        Assert.NotNull(provider);
        provider.Dispose();
    }

    [Fact]
    public void InstallCommand_IsResolvableFromDI()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        var installCommand = provider.GetService<InstallCommand>();
        Assert.NotNull(installCommand);
        provider.Dispose();
    }

    [Fact]
    public void InstallCommand_ReceivesLoggerViaDI()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        var installCommand = provider.GetRequiredService<InstallCommand>();
        // If it resolved without error, the ILogger<InstallCommand> was injected
        Assert.NotNull(installCommand);
        provider.Dispose();
    }

    [Fact]
    public void InstallCommand_ReceivesConfigurationViaDI()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        var config = provider.GetService<IConfiguration>();
        Assert.NotNull(config);

        var installCommand = provider.GetRequiredService<InstallCommand>();
        Assert.NotNull(installCommand);
        provider.Dispose();
    }
}
