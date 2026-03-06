using System.CommandLine;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Test.Cli.Commands;

namespace Test.Cli;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        ServiceProvider? serviceProvider = null;
        try
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            serviceProvider = serviceCollection.BuildServiceProvider();

            var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Test.Cli starting up.");

            var rootCommand = BuildRootCommand(serviceProvider);
            var exitCode = await rootCommand.InvokeAsync(args);
            return exitCode;
        }
        catch (Exception ex)
        {
            // Try to log the exception if logging is available
            try
            {
                var logger = serviceProvider?.GetService<ILogger<Program>>();
                if (logger != null)
                {
                    logger.LogError(ex, "Unhandled exception occurred.");
                }
                else
                {
                    Console.Error.WriteLine($"Unhandled exception: {ex}");
                }
            }
            catch
            {
                Console.Error.WriteLine($"Unhandled exception: {ex}");
            }

            return 1;
        }
        finally
        {
            if (serviceProvider is IAsyncDisposable asyncDisposable)
            {
                await asyncDisposable.DisposeAsync();
            }
            else
            {
                serviceProvider?.Dispose();
            }
        }
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        // Configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "TESTCLI_")
            .Build();

        services.AddSingleton<IConfiguration>(configuration);

        // Logging
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // Application services
        services.AddTransient<InstallCommand>();
        services.AddTestCliServices();
    }

    public static RootCommand BuildRootCommand(IServiceProvider serviceProvider)
    {
        var rootCommand = new RootCommand("Test CLI");

        // Install command
        var installCommand = InstallCommandHandler.CreateCommand();

        installCommand.SetHandler(() =>
        {
            var handler = serviceProvider.GetRequiredService<InstallCommandHandler>();
            var result = handler.Execute();
            if (result != 0)
            {
                Environment.ExitCode = result;
            }
        });

        rootCommand.AddCommand(installCommand);

        return rootCommand;
    }
}
