using System.Diagnostics;
using System.Xml.Linq;

namespace Test.Cli.Tests;

/// <summary>
/// L2-1.1: Project Structure and Target Framework
/// </summary>
public class L2_1_1_ProjectStructureTests
{
    private static string GetCsprojPath()
    {
        // Navigate from test bin directory to the source project
        var baseDir = AppContext.BaseDirectory;
        var repoRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "..", "src", "Test.Cli"));
        return Path.Combine(repoRoot, "Test.Cli.csproj");
    }

    [Fact]
    public void Csproj_HasExeOutputType()
    {
        var csprojPath = GetCsprojPath();
        Assert.True(File.Exists(csprojPath), $"csproj not found at {csprojPath}");

        var doc = XDocument.Load(csprojPath);
        var outputType = doc.Descendants("OutputType").FirstOrDefault()?.Value;
        Assert.Equal("Exe", outputType);
    }

    [Fact]
    public void Csproj_TargetsNet8OrLater()
    {
        var csprojPath = GetCsprojPath();
        var doc = XDocument.Load(csprojPath);
        var tfm = doc.Descendants("TargetFramework").FirstOrDefault()?.Value;

        Assert.NotNull(tfm);
        Assert.StartsWith("net", tfm);

        // Extract version number (e.g., "net8.0" -> 8, "net11.0" -> 11)
        var versionPart = tfm.Substring(3).Split('.')[0];
        Assert.True(int.TryParse(versionPart, out var version), $"Could not parse version from TFM '{tfm}'");
        Assert.True(version >= 8, $"Target framework version {version} is less than 8");
    }

    [Fact]
    public void Project_BuildsSuccessfully()
    {
        var csprojPath = GetCsprojPath();
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"build \"{csprojPath}\" --no-restore",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)!;
        process.WaitForExit(60000);
        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();

        Assert.Equal(0, process.ExitCode);
        Assert.Contains("Build succeeded", stdout);
    }
}
