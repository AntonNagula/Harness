# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project state

A freshly scaffolded .NET 10 console app: `Harness/Program.cs` contains only a "Hello, World!" `Main`. There are no tests, dependencies, or additional projects yet, so update this file as real architecture appears.

## Layout

- `Harness.slnx`: solution in the new XML `.slnx` format (requires .NET 9.0.200+ SDK / a recent IDE). Add new projects with `dotnet sln Harness.slnx add <path>.csproj`.
- `Harness/Harness.csproj`: `net10.0` executable with `ImplicitUsings` and `Nullable` enabled. Nullable warnings are expected to be respected.
- Namespace root: `Harness`. `Program.cs` uses a classic `class Program { static void Main }` entry point, not top-level statements.

## Commands

Run from the repo root:

```sh
dotnet build Harness.slnx
dotnet run --project Harness -- <args>
```

There is no test project yet. If one is added (e.g. `Harness.Tests`), run it with `dotnet test Harness.slnx`, and run a single test with `dotnet test --filter "FullyQualifiedName~<Name>"`.
