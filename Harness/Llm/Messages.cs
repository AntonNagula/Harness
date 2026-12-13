using System.Text.Json;

namespace Harness.Llm;

public enum Role { System, User, Assistant, Tool }

/// <summary>A request from the model to run a tool. Arguments are a JSON object.</summary>
public sealed record ToolCall(string Id, string Name, JsonElement Arguments);

/// <summary>The output of a tool call, sent back to the model.</summary>
public sealed record ToolResult(string CallId, string Content, bool IsError = false);
