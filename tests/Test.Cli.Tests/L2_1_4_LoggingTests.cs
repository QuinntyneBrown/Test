using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Test.Cli.Tests;

/// <summary>
/// L2-1.4: Logging
/// </summary>
public class L2_1_4_LoggingTests
{
    [Fact]
    public void Logging_IsConfiguredInDI()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        var loggerFactory = provider.GetService<ILoggerFactory>();
        Assert.NotNull(loggerFactory);
        provider.Dispose();
    }

    [Fact]
    public void ILogger_IsInjectableViaDI()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        var logger = provider.GetService<ILogger<Program>>();
        Assert.NotNull(logger);
        provider.Dispose();
    }

    [Fact]
    public void GenericLogger_IsResolvable()
    {
        var services = new ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        var logger = provider.GetService<ILogger<L2_1_4_LoggingTests>>();
        Assert.NotNull(logger);

        // Should be able to log without throwing
        logger.LogInformation("Test log message");
        provider.Dispose();
    }
}
