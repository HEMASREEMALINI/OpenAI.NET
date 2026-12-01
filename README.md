# OpenAI.NET PHASE 1 


A .NET 9 class library providing a strongly-typed wrapper around the OpenAI API, built following clean architecture principles with full unit test, acceptance test, and CI/CD coverage.

## Solution Structure

```
OpenAI.NET (repo root)
├── .gitignore
├── LICENSE
├── .github/workflows/dotnet.yml          # CI pipeline (auto-generated, do not edit directly)
├── OpenAI.NET/                           # Main library project
│   ├── OpenAI.NET.csproj
│   └── OpenAI.NET.sln
├── OpenAI.NET.Tests.Unit/                # Unit test project
├── OpenAI.NET.Infrastructure.Build/      # CI pipeline generator (ADotNet)
└── OpenAI.NET.Test.Acceptance/           # Acceptance test project
```

## Projects

### `OpenAI.NET` — Main Library

Targets **.NET 9** and follows a layered folder (clean/onion) convention in preparation for implementation:

| Folder | Purpose |
|---|---|
| `Models\` | DTOs / data contracts (e.g. OpenAI request and response payloads) |
| `Brokers\` | Low-level wrappers around external dependencies (e.g. HTTP calls to the OpenAI API) |
| `Clients\` | Higher-level orchestration clients consumed by users of this library |
| `Services\` | Business/application logic layered above brokers |

These folders are currently scaffolding — no implementation code has been added yet.

### `OpenAI.NET.Tests.Unit` — Unit Tests

An xUnit test project (`IsPackable=false`, with `coverlet.collector` for code coverage). Includes a global `using Xunit;` so test files don't need to repeat the import. Currently contains a placeholder smoke test (`DeleteMe.cs`) verifying the test project is wired up correctly.

### `OpenAI.NET.Test.Acceptance` — Acceptance Tests

Same xUnit setup as the unit test project, with an additional reference to **ADotNet**, enabling future acceptance tests that validate the generated CI pipeline itself (e.g. asserting the workflow YAML contains expected steps).

### `OpenAI.NET.Infrastructure.Build` — Pipeline as Code

A standalone console application (not a library — `OutputType=Exe`) that uses the **[ADotNet](https://www.nuget.org/packages/ADotNet)** library to generate the GitHub Actions workflow as strongly-typed C# instead of hand-written YAML.

Running this project (`dotnet run`) regenerates `.github/workflows/dotnet.yml` with:

1. **Triggers** — runs on push to `main` and on pull requests targeting `main`.
2. **Checkout** — pulls the repository code (`actions/checkout@v5`).
3. **Setup .NET** — installs the .NET 9 SDK (`actions/setup-dotnet@v5`).
4. **Restore** — `dotnet restore OpenAI.NET/OpenAI.NET.sln`.
5. **Build** — `dotnet build OpenAI.NET/OpenAI.NET.sln --no-restore`.
6. **Test** — `dotnet test OpenAI.NET/OpenAI.NET.sln --no-build --verbosity normal`.

The output file path is resolved via `[CallerFilePath]`, which captures the source file's location at compile time and walks up to the repository root — making path resolution independent of the current working directory, regardless of whether the project is run via the CLI or the Visual Studio debugger.

> **Note:** Always update the pipeline by editing `Class1.cs` and re-running the project — the generated `dotnet.yml` should not be edited by hand.

## Licensing

This project is licensed under the MIT License — see [`LICENSE`](./LICENSE) for details. Every source file includes a copyright header consistent with the license.

## Getting Started

```powershell
# Restore, build, and test the whole solution
dotnet restore OpenAI.NET/OpenAI.NET.sln
dotnet build OpenAI.NET/OpenAI.NET.sln
dotnet test OpenAI.NET/OpenAI.NET.sln
```
