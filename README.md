# Stryker.NET multi-target repro: "Initial test run could not be completed."

In solution mode, Stryker.NET aborts with `Initial test run could not be completed.` although all tests pass, because MSTest 4.x gives the net48 and net10.0 builds of a multi-targeted test project identical test case IDs, which Stryker then counts as duplicate "sub cases" in one session.

## Solution layout

| Project | Target framework(s) | References |
|---|---|---|
| `src/MyLib.Legacy` | `net48` | - |
| `src/MyLib.Core` | `net48;net10.0` | `MyLib.Legacy` (net48 only) |
| `test/MyLib.Core.Test` | `net48;net10.0` | `MyLib.Core` |

Stryker picks `net48` for `MyLib.Legacy` and `net10.0` for `MyLib.Core`, so both variants of `MyLib.Core.Test` are discovered in the same session.

## Prerequisites

- Windows
- .NET 10 SDK
- .NET Framework 4.8 (Developer Pack / targeting pack or reference assemblies)

## Steps to reproduce

```
dotnet tool restore
dotnet restore
dotnet stryker
```

(`dotnet build` and `dotnet test` pass for both target frameworks.)

Note: `dotnet restore` is required on a fresh clone. Without `obj/project.assets.json`, Stryker's project analysis logs `simulated build failed`, does not detect `MyLib.Legacy` as a mutable project, and the bug does not show up.

## Expected behavior

The initial test run succeeds for both mutable projects and Stryker produces a mutation report.

## Actual behavior

```
[INF] Number of tests found: 5 for project ...\src\MyLib.Legacy\MyLib.Legacy.csproj. Initial test run started.
[DBG] Runner 1: Received testrun complete.
[DBG] Runner 1: Test session finished.
[DBG] Initial test run output: .
[INF] Number of tests found: 5 for project ...\src\MyLib.Core\MyLib.Core.csproj. Initial test run started.
[DBG] Runner 1: Received testrun complete.
[DBG] Runner 1: Test session finished.
[DBG] Initial test run output: .
Stryker.NET failed to mutate your project. For more information see the logs below:

Initial test run could not be completed.
```

## Workaround

Add `"target-framework": "net48"` to `stryker-config.json`. Then only one variant of the test project is discovered and the run completes (downside: code compiled only for `net10.0` is not mutated).

## Versions

- Stryker.NET 5.2.0 (VsTest runner, solution mode)
- MSTest 4.4.1 (MSTest.TestAdapter / MSTest.TestFramework)
- Microsoft.NET.Test.Sdk 18.10.1
