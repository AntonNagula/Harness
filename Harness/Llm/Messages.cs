using System.Text.Json;

namespace Harness.Llm;

public enum Role { System, User, Assistant, Tool }

/// <summary>A request from the model to run a tool. Arguments are a JSON object.</summary>
public sealed record ToolCall(string Id, string Name, JsonElement Arguments);

/// <summary>The output of a tool call, sent back to the model.</summary>
public sealed record ToolResult(string CallId, string Content, bool IsError = false);

/// <summary>
/// One entry in the conversation. An assistant message with no tool calls ends the agent loop.
/// A tool message carries exactly one <see cref="ToolResult"/>.
/// </summary>
public sealed record Message(
    Role Role,
    string? Text = null,
    IReadOnlyList<ToolCall>? ToolCalls = null,
    ToolResult? ToolResult = null)
{
    public bool HasToolCalls => ToolCalls is { Count: > 0 };
}

/// <summary>What a provider needs to describe a tool to the model.</summary>
public sealed record ToolDefinition(string Name, string Description, JsonElement InputSchema);
