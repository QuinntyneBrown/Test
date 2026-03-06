using Microsoft.Extensions.Logging;

namespace Test.Cli.Services;

/// <summary>
/// Installs Claude Code skill files into the .claude/skills directory.
/// </summary>
public class SkillInstaller : ISkillInstaller
{
    private readonly ILogger<SkillInstaller> _logger;

    public SkillInstaller(ILogger<SkillInstaller> logger)
    {
        _logger = logger;
    }

    public string Install(string projectRoot)
    {
        var skillsDir = Path.Combine(projectRoot, ".claude", "skills", "test");
        var skillFilePath = Path.Combine(skillsDir, "SKILL.md");

        // Create directory hierarchy if it doesn't exist
        if (!Directory.Exists(skillsDir))
        {
            _logger.LogInformation("Creating skill directory: {SkillsDir}", skillsDir);
            Directory.CreateDirectory(skillsDir);
        }

        // Check if file already exists (log warning if overwriting)
        if (File.Exists(skillFilePath))
        {
            _logger.LogWarning("Overwriting existing skill file: {SkillFilePath}", skillFilePath);
        }

        // Write the skill file content
        File.WriteAllText(skillFilePath, GetSkillContent());

        return skillFilePath;
    }

    /// <summary>
    /// Returns the skill file content.
    /// </summary>
    internal static string GetSkillContent()
    {
        return """
            ---
            name: test
            description: Run all automated tests, validate acceptance criteria coverage, audit frontend UI, and ensure everything passes across multiple validation runs.
            user-invocable: true
            ---

            # test

            Comprehensive test runner and validation skill for backend and frontend projects.

            ## Instructions

            When this skill is invoked, follow ALL steps below in order.

            ### Step 1: Run All Backend Tests

            1. Detect the backend test framework in the project:
               - .NET: Look for xUnit, NUnit, or MSTest references in `.csproj` files. Run `dotnet test` with verbosity normal.
               - Node.js: Look for Jest, Vitest, or Mocha in `package.json`. Run the appropriate test command.
               - Python: Look for pytest or unittest. Run `pytest -v` or `python -m unittest discover`.
            2. Run ALL backend tests. Do not skip any test suites.
            3. Collect and report all results including pass count, fail count, and error details.

            ### Step 2: Run All Frontend Tests

            1. Detect frontend test frameworks in the project:
               - Look for Vitest, Jest, Karma, or Testing Library in `package.json`.
               - Run the appropriate test command (e.g., `npm test`, `npx vitest run`).
            2. Run ALL frontend unit and component tests. Do not skip any.
            3. Collect and report all results.

            ### Step 3: Ensure No Skipped or Ignored Tests

            1. Search the entire codebase for skipped or ignored test markers:
               - .NET: `[Fact(Skip=`, `[Theory(Skip=`, `[Ignore]`, `#if SKIP`
               - JavaScript/TypeScript: `xit(`, `xdescribe(`, `it.skip(`, `describe.skip(`, `test.skip(`
               - Python: `@pytest.mark.skip`, `@unittest.skip`, `self.skipTest`
            2. If ANY skipped or ignored tests are found, report them as failures.
            3. Every skipped test must be either re-enabled and fixed, or deleted with justification.

            ### Step 4: Acceptance Criteria Traceability

            1. Check if `docs/specs/L1.md` and `docs/specs/L2.md` exist in the project root.
            2. If they exist, parse every acceptance criterion (lines matching `- AC-\d+:`) from `L2.md`.
            3. For each acceptance criterion, verify that at least one test exists that covers it:
               - Search test files for references to the L2 requirement ID or AC description.
               - Check test names, comments, and assertions for traceability.
            4. Produce a traceability report listing each AC and its covering test(s).
            5. Report any acceptance criteria that lack test coverage as failures that must be resolved.

            ### Step 5: Frontend UI Design Audit (if web frontend exists)

            1. Check if the project has a web frontend (look for `index.html`, `src/App.tsx`, `src/App.vue`, `angular.json`, or similar markers).
            2. If a web frontend exists, perform the following audit:
               - **Design comparison**: Verify a recent UI audit has been completed comparing the rendered UI to the design specifications. If no audit exists, create one.
               - **Font verification**: Check that all font families referenced in stylesheets are properly loaded. Verify `@font-face` declarations, Google Fonts links, or font package imports are present and correct.
               - **Icon verification**: Check that all icon libraries (e.g., Material Icons, Font Awesome, Lucide) are properly imported and icons render without missing glyph placeholders.
               - **Stylesheet verification**: Verify CSS/SCSS/Tailwind configuration is correct. Check for missing imports, broken `@apply` directives, unresolved CSS custom properties, and proper build-time processing.
            3. Report any UI rendering issues as failures.

            ### Step 6: Playwright E2E Tests (if web frontend exists)

            1. Check if the project has a web frontend.
            2. If it does, verify that Playwright end-to-end tests exist:
               - Check for a Playwright config file (`playwright.config.ts` or `playwright.config.js`).
               - For each acceptance criterion in `docs/specs/L2.md`, verify a corresponding Playwright e2e test exists.
            3. If any acceptance criteria lack Playwright e2e test coverage, create the missing tests.
            4. Run all Playwright e2e tests and report results.

            ### Step 7: Five-Pass Validation Loop

            Repeat the following up to 5 times:

            1. Run all backend tests (Step 1).
            2. Run all frontend tests (Step 2).
            3. Check for skipped tests (Step 3).
            4. Validate AC traceability (Step 4).
            5. Run UI audit if applicable (Step 5).
            6. Run Playwright e2e tests if applicable (Step 6).
            7. If ALL checks pass, report success and stop — do not continue to the next pass.
            8. If ANY check fails, fix the identified issues and proceed to the next pass.
            9. Report the pass number (e.g., "Pass 1/5", "Pass 2/5") and summarize results for each iteration.
            10. If after 5 passes there are still failures, report the remaining issues clearly.
            """;
    }
}
