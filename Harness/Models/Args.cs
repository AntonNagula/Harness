using System.Text.Json;
using Harness.Tools.Interfaces;

namespace Harness.Models;

internal static class Args
{
    public static string Required(JsonElement args, string name) =>
        Optional(args, name) ?? throw new ToolException($"Missing required string argument '{name}'.");

    public static string? Optional(JsonElement args, string name) =>
        args.ValueKind == JsonValueKind.Object
        && args.TryGetProperty(name, out var v)
        && v.ValueKind == JsonValueKind.String
            ? v.GetString()
            : null;

    public static int OptionalInt(JsonElement args, string name, int fallback) =>
        args.ValueKind == JsonValueKind.Object
        && args.TryGetProperty(name, out var v)
        && v.TryGetInt32(out var i)
            ? i
            : fallback;

    public static JsonElement Schema(string json) => JsonDocument.Parse(json).RootElement.Clone();
}