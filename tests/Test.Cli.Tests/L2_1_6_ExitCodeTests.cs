using System.Diagnostics;

namespace Test.Cli.Tests;

/// <summary>
/// L2-1.6: Exit Codes
/// </summary>
public class L2_1_6_ExitCodeTests
{
    private static string GetCsprojPath()
    {
        var baseDir = AppContext.BaseDirectory;
        var repoRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", ".."));
        return Path.Combine(repoRoot, "src", "Test.Cli", "Test.Cli.csproj");
    }

    private static (int ExitCode, string StdOut, string StdErr) RunCli(string arguments, int timeoutMs = 30000)
    {
        var csprojPath = GetCsprojPath();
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
    public void Success_ReturnsZeroExitCode()
    {
        // --help is a successful command that returns 0
        var (exitCode, _, _) = RunCli("--help");
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void KnownError_ReturnsNonZeroExitCode()
    {
        // Unrecognized argument is a known handled error
        var (exitCode, _, _) = RunCli("--unknown-flag");
        Assert.NotEqual(0, exitCode);
    }

    [Fact]
    public async Task Main_ReturnsZeroOnSuccess()
    {
        // Calling Main with --help should return 0
        var exitCode = await Program.Main(["--help"]);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public async Task Main_ReturnsNonZeroOnUnrecognizedArgs()
    {
        var exitCode = await Program.Main(["--nonexistent"]);
        Assert.NotEqual(0, exitCode);
    }
}
