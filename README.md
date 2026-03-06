# Test.Cli

A .NET CLI tool that installs Claude Code skills for test automation and validation.

## Installation

```bash
dotnet tool install --global QuinntyneBrown.Test.Cli
```

## Usage

```bash
# Show help
test-cli --help

# Install the test skill into the current project
test-cli install
```

The `install` command detects the project root (by looking for `.csproj`, `.sln`, or `.git` markers) and creates a `.claude/skills/test.md` skill file that instructs Claude Code to:

- Run all backend and frontend tests
- Ensure no tests are skipped or ignored
- Verify acceptance criteria traceability against `docs/specs/L2.md`
- Audit frontend UI against designs (fonts, icons, stylesheets)
- Run Playwright end-to-end tests
- Iterate up to five passes until everything passes

## Development

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download) (or later)

### Build

```bash
dotnet build Test.Cli.slnx
```

### Test

```bash
dotnet test Test.Cli.slnx
```

### Pack

```bash
dotnet pack src/Test.Cli/Test.Cli.csproj -c Release
```

## Project Structure

```
src/Test.Cli/          # Main CLI application
tests/Test.Cli.Tests/  # xUnit acceptance tests
docs/specs/            # L1 and L2 requirements
```
