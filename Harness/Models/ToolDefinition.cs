using System.Text.Json;

namespace Harness.Models;

/// <summary>What a provider needs to describe a tool to the model.</summary>
public sealed record ToolDefinition(string Name, string Description, JsonElement InputSchema);