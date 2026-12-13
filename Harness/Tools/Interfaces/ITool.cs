using System.Text.Json;
using Harness.Models;

namespace Harness.Tools.Interfaces;

public interface ITool
{
    ToolDefinition Definition { get; }

    /// <summary>Runs the tool. Throw to report an error; the loop turns it into an error result for the model.</summary>
    Task<string> ExecuteAsync(JsonElement arguments, CancellationToken ct);
}

/// <summary>Thrown for bad input from the model; the message is shown to the model as-is.</summary>
public sealed class ToolException : Exception
{
    public ToolException(string message) : base(message)
    {
    }
}
