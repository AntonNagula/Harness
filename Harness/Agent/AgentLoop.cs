using Harness.Llm;
using Harness.Tools;
using Harness.Tools.Interfaces;

namespace Harness.Agent;

public sealed record AgentOptions
{
    public int MaxSteps { get; init; } = 20;
    public int MaxToolOutputChars { get; init; } = 20_000;
    public string SystemPrompt { get; init; } =
        "You are a coding agent. Use the tools to inspect and change files in the workspace. " +
        "When the task is done, reply with a short summary and no tool calls.";
}

public sealed record AgentResult(string? FinalText, int Steps, bool HitStepLimit, IReadOnlyList<Message> Transcript);

/// <summary>
/// The core loop: ask the model, run any tool calls it makes, feed results back, repeat
/// until the model answers without tool calls or the step limit is reached.
/// </summary>
public sealed class AgentLoop
{
    private readonly ILlmClient _llm;
    private readonly ToolRegistry _tools;
    private readonly AgentOptions _options;

    public AgentLoop(ILlmClient llm, ToolRegistry tools, AgentOptions? options = null)
    {
        _llm = llm;
        _tools = tools;
        _options = options ?? new AgentOptions();
    }

    /// <summary>Raised for every message added to the transcript (for logging/UI).</summary>
    public event Action<Message>? MessageAdded;

    public async Task<AgentResult> RunAsync(string task, CancellationToken ct = default)
    {
        var history = new List<Message>();
        Add(history, new Message(Role.System, _options.SystemPrompt));
        Add(history, new Message(Role.User, task));

        for (var step = 1; step <= _options.MaxSteps; step++)
        {
            var reply = await _llm.CompleteAsync(history, _tools.Definitions, ct);
            Add(history, reply);

            if (!reply.HasToolCalls)
                return new AgentResult(reply.Text, step, false, history);

            foreach (var call in reply.ToolCalls!)
                Add(history, new Message(Role.Tool, ToolResult: await ExecuteAsync(call, ct)));
        }

        return new AgentResult(null, _options.MaxSteps, true, history);
    }

    private async Task<ToolResult> ExecuteAsync(ToolCall call, CancellationToken ct)
    {
        if (!_tools.TryGet(call.Name, out var tool))
            return new ToolResult(call.Id, $"Unknown tool '{call.Name}'.", IsError: true);
        try
        {
            return new ToolResult(call.Id, Truncate(await tool.ExecuteAsync(call.Arguments, ct)));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var text = ex is ToolException ? ex.Message : $"{ex.GetType().Name}: {ex.Message}";
            return new ToolResult(call.Id, text, IsError: true);
        }
    }

    private string Truncate(string s) =>
        s.Length <= _options.MaxToolOutputChars
            ? s
            : s[.._options.MaxToolOutputChars] + $"\n... [truncated {s.Length - _options.MaxToolOutputChars} chars]";

    private void Add(List<Message> history, Message message)
    {
        history.Add(message);
        MessageAdded?.Invoke(message);
    }
}
