namespace Test.Cli.Services;

/// <summary>
/// Installs Claude Code skill files into a project.
/// </summary>
public interface ISkillInstaller
{
    /// <summary>
    /// Installs the test.md skill file into the .claude/skills directory
    /// under the given project root.
    /// </summary>
    /// <param name="projectRoot">The project root directory path.</param>
    /// <returns>The full path to the installed skill file.</returns>
    string Install(string projectRoot);
}
