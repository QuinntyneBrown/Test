using Microsoft.Extensions.Logging;

namespace Test.Cli.Services;

/// <summary>
/// Detects the project root directory by walking up the directory tree
/// and looking for .csproj, .sln, or .git markers.
/// </summary>
public class ProjectDetector : IProjectDetector
{
    private readonly ILogger<ProjectDetector> _logger;

    public ProjectDetector(ILogger<ProjectDetector> logger)
    {
        _logger = logger;
    }

    public string? DetectProjectRoot(string startDirectory)
    {
        var directory = new DirectoryInfo(startDirectory);

        while (directory != null)
        {
            if (HasProjectMarker(directory))
            {
                _logger.LogDebug("Detected project root at: {ProjectRoot}", directory.FullName);
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }

    private static bool HasProjectMarker(DirectoryInfo directory)
    {
        // Check for .csproj files
        if (directory.GetFiles("*.csproj").Length > 0)
            return true;

        // Check for .sln files
        if (directory.GetFiles("*.sln").Length > 0)
            return true;

        // Check for .git directory
        if (Directory.Exists(Path.Combine(directory.FullName, ".git")))
            return true;

        return false;
    }
}
