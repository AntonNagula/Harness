using System.Text.Json;

namespace Harness.Models;

/// <summary>A request from the model to run a tool. Arguments are a JSON object.</summary>
public sealed record ToolCall(string Id, string Name, JsonElement Arguments);