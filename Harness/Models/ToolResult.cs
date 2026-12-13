namespace Harness.Models;

/// <summary>The output of a tool call, sent back to the model.</summary>
public sealed record ToolResult(string CallId, string Content, bool IsError = false);