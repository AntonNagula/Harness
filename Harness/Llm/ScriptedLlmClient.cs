using System.Text.Json;
using Harness.Constants;
using Harness.Models;

namespace Harness.Llm;

/// <summary>
/// A fake model that replays a fixed list of assistant turns from a JSON file, ignoring the history.
/// Format: an array of steps, each <c>{ "text": "...", "tool_calls": [ { "name": "...", "arguments": { ... } } ] }</c>.
/// A step without tool_calls is a final answer. Once the script runs out, it returns a final message.
/// </summary>
public sealed class ScriptedLlmClient : ILlmClient
{
    private readonly IReadOnlyList<Message> _steps;
    private int _next;

    public ScriptedLlmClient(IReadOnlyList<Message> steps)
    {
        _steps = steps;
    }

    public static ScriptedLlmClient FromFile(string path) => FromJson(File.ReadAllText(path));

    public static ScriptedLlmClient FromJson(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new FormatException("Script must be a JSON array of steps.");

        var steps = new List<Message>();
        var callNo = 0;
        foreach (var step in doc.RootElement.EnumerateArray())
        {
            var text = step.TryGetProperty("text", out var t) ? t.GetString() : null;
            var calls = new List<ToolCall>();
            if (step.TryGetProperty("tool_calls", out var tc))
            {
                foreach (var call in tc.EnumerateArray())
                {
                    var name = call.GetProperty("name").GetString()
                               ?? throw new FormatException("tool_calls[].name is required.");

                    JsonElement args;
                    if (call.TryGetProperty("arguments", out var a))
                    {
                        args = a.Clone();
                    }
                    else
                    {
                        args = JsonDocument.Parse("{}").RootElement.Clone();
                    }

                    calls.Add(new ToolCall($"call_{++callNo}", name, args));
                }
            }

            steps.Add(new Message(Role.Assistant, text, calls));
        }

        return new ScriptedLlmClient(steps);
    }

    public Task<Message> CompleteAsync(IReadOnlyList<Message> history, IReadOnlyList<ToolDefinition> tools,
        CancellationToken ct = default)
    {
        if (_next < _steps.Count)
        {
            var msg = _steps[_next++];
            return Task.FromResult(msg);
        }

        var msg2 = new Message(Role.Assistant, "(script finished)");
        return Task.FromResult(msg2);
    }
}