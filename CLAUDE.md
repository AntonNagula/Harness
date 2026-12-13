# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A minimal coding-agent harness in .NET 10: a loop that asks an LLM for the next turn, runs the tools it calls inside a sandboxed workspace directory, and feeds the results back. No real LLM provider exists yet. The only `ILlmClient` is `ScriptedLlmClient`, which replays canned turns from a JSON file. There are no NuGet dependencies and no test project.

## Commands

Run from the repo root:

```sh
dotnet build Harness.slnx
dotnet run --project Harness -- --script scripts/demo.json [--workspace <dir>] [--max-steps <n>] [--transcript <out.json>] "<task>"
```

- `--script` and the positional task are both required. Without them the app prints usage and exits with code 2.
- Exit code 1 means the step limit was hit. 0 means the model finished.
- The default workspace is `./.harness-workspace`, relative to the current directory. It is created if missing and is git-ignored. `run_shell` really executes commands there (`cmd.exe` on Windows, `/bin/sh` elsewhere).

There is no test project. If one is added (e.g. `Harness.Tests`), register it with `dotnet sln Harness.slnx add <path>.csproj`, run it with `dotnet test Harness.slnx`, and run a single test with `dotnet test --filter "FullyQualifiedName~<Name>"`.

## Architecture

The flow is `Program` → `AgentLoop` → `ILlmClient` + `ToolRegistry` → `ITool` → `Workspace`.

- **`Agent/AgentLoop.cs`**: the core loop. It seeds the history with the system prompt and user task, then on each step calls `ILlmClient.CompleteAsync(history, tools)`. An assistant message with **no tool calls ends the run**. Otherwise each `ToolCall` runs in order and is appended as one `Role.Tool` message. The loop also handles errors:
  - Unknown tools and thrown exceptions become `ToolResult(IsError: true)` sent back to the model, never crashes.
  - A `ToolException` message is shown to the model verbatim. Other exceptions are prefixed with their type name.
  - Cancellation propagates.
  - Tool output is truncated to `AgentOptions.MaxToolOutputChars`.
  - `MessageAdded` fires for every message. `Program` uses it for console output.
- **`Llm/`**: a provider-neutral message model (`Message`, `ToolCall`, `ToolResult`). `ToolDefinition` (name, description and a JSON-Schema `InputSchema`) is in `Models/`, next to the `Args` helpers. To add a real provider, implement `ILlmClient` and map these records to and from the provider's wire format. `Program` currently hardwires `ScriptedLlmClient`.
- **`ScriptedLlmClient`**: it ignores history and returns the steps from a JSON array in order (`{ "text": ..., "tool_calls": [{ "name", "arguments" }] }`). It assigns ids `call_1`, `call_2`, ... and returns `"(script finished)"` once exhausted. `scripts/demo.json` shows the format and tests that path escapes are blocked.
- **`Tools/`**: each tool implements `ITool` (a `Definition` plus `ExecuteAsync(JsonElement, ct)`) and is registered in `ToolRegistry.Default`. Built-in tools are `read_file`, `write_file` and `list_dir` (one class per file in `Tools/FileTools/`), plus `run_shell` (`Tools/ShellTool.cs`). To add a tool, write an `ITool` class, build its schema with `Args.Schema("""{...}""")`, read its arguments with `Args.Required`/`Optional`/`OptionalInt` (from `Models/Args.cs`, which throw `ToolException` on bad input), and add it to `ToolRegistry.Default`.
- **`Workspace`**: the sandbox boundary. Every model-supplied path must go through `Workspace.Resolve`, which throws if the path escapes the root (comparison is case-insensitive on Windows), and be reported back via `Workspace.Relative`. `run_shell` only sets the working directory, so the shell itself is **not** sandboxed.

## Conventions

- The `.csproj` targets `net10.0` with `ImplicitUsings` and `Nullable` enabled. Respect nullable warnings.
- The namespace root is `Harness`, with sub-namespaces matching folders (`Harness.Agent`, `Harness.Llm`, `Harness.Models`, `Harness.Tools`, `Harness.Tools.FileTools`, `Harness.Tools.Interfaces`). Each tool class goes in its own file.
- `Program.cs` uses a classic `class Program` with `static async Task<int> Main`, not top-level statements. Argument parsing is hand-rolled.
- Data types are sealed records. Classes use constructor injection into `private readonly _fields`.
- `Harness.slnx` is the new XML solution format (needs SDK 9.0.200+).
