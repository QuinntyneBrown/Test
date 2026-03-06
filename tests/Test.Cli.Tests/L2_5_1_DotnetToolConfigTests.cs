using Xunit;

namespace Test.Cli.Tests;

public class L2_5_1_DotnetToolConfigTests
{
    private readonly string _csprojPath = Path.Combine(
        Directory.GetCurrentDirectory(), "..", "..", "..", "..", "..", "src", "Test.Cli", "Test.Cli.csproj");

    private string GetCsprojContent()
    {
        // Navigate from test output dir to the actual csproj
        var path = Path.GetFullPath(_csprojPath);
        Assert.True(File.Exists(path), $"Could not find csproj at {path}");
        return File.ReadAllText(path);
    }

    [Fact]
    public void Csproj_HasPackAsTool()
    {
        var content = GetCsprojContent();
        Assert.Contains("<PackAsTool>true</PackAsTool>", content);
    }

    [Fact]
    public void Csproj_HasToolCommandName()
    {
        var content = GetCsprojContent();
        Assert.Contains("<ToolCommandName>", content);
    }

    [Fact]
    public void Csproj_HasPackageMetadata()
    {
        var content = GetCsprojContent();
        Assert.Contains("<PackageId>", content);
        Assert.Contains("<Version>", content);
        Assert.Contains("<Authors>", content);
        Assert.Contains("<Description>", content);
    }

    [Fact]
    public void Csproj_IsPackable()
    {
        var content = GetCsprojContent();
        Assert.Contains("<PackAsTool>true</PackAsTool>", content);
        Assert.DoesNotContain("<IsPackable>false</IsPackable>", content);
    }
}
