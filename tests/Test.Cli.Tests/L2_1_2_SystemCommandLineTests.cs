using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Cli.Tests;

/// <summary>
/// L2-1.2: System.CommandLine Integration
/// </summary>
public class L2_1_2_SystemCommandLineTests
{
    private static string GetExecutablePath()
    {
        var baseDir = AppContext.BaseDirectory;
        var repoRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", ".."));
        var csprojPath = Path.Combine(repoRoot, "src", "Test.Cli", "Test.Cli.csproj");
        return csprojPath;
    }

    private static (int ExitCode, string StdOut, string StdErr) RunCli(string arguments, int timeoutMs = 30000)
    {
        var csprojPath = GetExecutablePath();
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{csprojPath}\" --no-build -- {arguments}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)!;
        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit(timeoutMs);

        return (process.ExitCode, stdout, stderr);
    }

    [Fact]
    public void Help_OutputsUsageInfo()
    {
        var (exitCode, stdout, _) = RunCli("--help");

        Assert.Equal(0, exitCode);
        Assert.Contains("Test CLI", stdout);
        Assert.Contains("install", stdout);
    }

    [Fact]
    public void Help_ShowsInstallCommand()
    {
        var (exitCode, stdout, _) = RunCli("--help");

        Assert.Equal(0, exitCode);
        Assert.Contains("install", stdout);
    }

    [Fact]
    public void UnrecognizedArguments_ReturnNonZeroExitCode()
    {
        var (exitCode, _, stderr) = RunCli("--nonexistent-flag");

        Assert.NotEqual(0, exitCode);
    }

    [Fact]
    public void RootCommand_HasDescription()
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        Program.ConfigureServices(services);
        var provider = services.BuildServiceProvider();
        var rootCommand = Program.BuildRootCommand(provider);

        Assert.Equal("Test CLI", rootCommand.Description);
        provider.Dispose();
    }
}
