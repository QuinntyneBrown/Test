using System.CommandLine;
using Microsoft.Extensions.Logging;
using Test.Cli.Services;

namespace Test.Cli.Commands;

/// <summary>
/// Handler for the 'install' command that installs Claude Code skill files.
/// </summary>
public class InstallCommandHandler
{
    private readonly IProjectDetector _projectDetector;
    private readonly ISkillInstaller _skillInstaller;
    private readonly ILogger<InstallCommandHandler> _logger;

    public InstallCommandHandler(
        IProjectDetector projectDetector,
        ISkillInstaller skillInstaller,
        ILogger<InstallCommandHandler> logger)
    {
        _projectDetector = projectDetector;
        _skillInstaller = skillInstaller;
        _logger = logger;
    }

    /// <summary>
    /// Creates the install Command for registration with the root command.
    /// </summary>
    public static Command CreateCommand()
    {
        var command = new Command("install", "Install Claude Code skill files into the current project");
        return command;
    }

    /// <summary>
    /// Executes the install command logic using the current working directory.
    /// </summary>
    /// <returns>0 on success, 1 on failure.</returns>
    public int Execute()
    {
        return Execute(Directory.GetCurrentDirectory(), Console.Out, Console.Error);
    }

    /// <summary>
    /// Executes the install command logic with injectable IO for testing.
    /// </summary>
    /// <param name="workingDirectory">The working directory to search from.</param>
    /// <param name="stdout">Standard output writer.</param>
    /// <param name="stderr">Standard error writer.</param>
    /// <returns>0 on success, 1 on failure.</returns>
    public int Execute(string workingDirectory, TextWriter stdout, TextWriter stderr)
    {
        try
        {
            var projectRoot = _projectDetector.DetectProjectRoot(workingDirectory);

            if (projectRoot == null)
            {
                stderr.WriteLine("Error: Could not detect project root. No .csproj, .sln, or .git found in current directory or ancestors.");
                return 1;
            }

            var installedPath = _skillInstaller.Install(projectRoot);
            stdout.WriteLine($"Skill installed successfully: {installedPath}");
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to install skill");
            stderr.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }
}
