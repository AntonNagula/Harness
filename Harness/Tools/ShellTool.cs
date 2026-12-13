using System.Diagnostics;
using System.Text.Json;
using Harness.Llm;
using Harness.Models;
using Harness.Tools.Interfaces;

namespace Harness.Tools;

/// <summary>Runs a shell command with the workspace as working directory (cmd.exe on Windows, /bin/sh elsewhere).</summary>
public sealed class ShellTool : ITool
{
    private const int DefaultTimeoutSeconds = 60;

    private readonly Workspace _ws;

    public ShellTool(Workspace ws)
    {
        _ws = ws;
    }

    public ToolDefinition Definition { get; } = new(
        Name: "run_shell",
        Description: "Run a shell command in the workspace directory and return exit code, stdout and stderr.",
        InputSchema: Args.Schema("""
                                 {"type":"object","properties":{"command":{"type":"string"},"timeout_seconds":{"type":"integer"}},"required":["command"]}
                                 """));

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken ct)
    {
        var command = Args.Required(arguments, "command");
        var timeout = TimeSpan.FromSeconds(Args.OptionalInt(arguments, "timeout_seconds", DefaultTimeoutSeconds));

        var psi = OperatingSystem.IsWindows()
            ? new ProcessStartInfo("cmd.exe", $"/d /s /c \"{command}\"")
            : new ProcessStartInfo("/bin/sh", ["-c", command]);

        psi.WorkingDirectory = _ws.Root;
        psi.RedirectStandardOutput = true;
        psi.RedirectStandardError = true;
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;

        using var process = Process.Start(psi) ?? throw new ToolException("Failed to start process.");
        var stdoutTask = process.StandardOutput.ReadToEndAsync(ct);
        var stderrTask = process.StandardError.ReadToEndAsync(ct);

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(timeout);

        try
        {
            await process.WaitForExitAsync(timeoutCts.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            ct.ThrowIfCancellationRequested();
            throw new ToolException($"Command timed out after {timeout.TotalSeconds:0}s.");
        }

        await Task.WhenAll(stdoutTask, stderrTask);
        var result =
            $"exit code: {process.ExitCode}\n--- stdout ---\n{stdoutTask.Result}\n--- stderr ---\n{stderrTask.Result}";
        return result;
    }
}