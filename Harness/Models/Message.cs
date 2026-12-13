using Harness.Constants;
using Harness.Llm;

namespace Harness.Models;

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