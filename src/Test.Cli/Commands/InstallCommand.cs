using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Test.Cli.Commands;

/// <summary>
/// Legacy wrapper for the install command. Delegates to InstallCommandHandler.
/// </summary>
public class InstallCommand
{
    private readonly InstallCommandHandler _handler;
    private readonly ILogger<InstallCommand> _logger;
    private readonly IConfiguration _configuration;

    public InstallCommand(
        InstallCommandHandler handler,
        ILogger<InstallCommand> logger,
        IConfiguration configuration)
    {
        _handler = handler;
        _logger = logger;
        _configuration = configuration;
    }

    public Task<int> ExecuteAsync(string? packageName = null)
    {
        _logger.LogInformation("Install command executed.");
        var exitCode = _handler.Execute();
        return Task.FromResult(exitCode);
    }
}
