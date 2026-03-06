namespace Test.Cli.Services;

/// <summary>
/// Detects the project root directory by searching for project markers.
/// </summary>
public interface IProjectDetector
{
    /// <summary>
    /// Finds the project root by searching the given directory and its ancestors
    /// for .csproj, .sln, or .git markers.
    /// </summary>
    /// <param name="startDirectory">The directory to start searching from.</param>
    /// <returns>The project root path, or null if no marker is found.</returns>
    string? DetectProjectRoot(string startDirectory);
}
