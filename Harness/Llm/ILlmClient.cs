using Harness.Models;

namespace Harness.Llm;

/// <summary>
/// The agent's "brain". Implement this to plug in a real provider.
/// Returns the next assistant message given the full history and the available tools.
/// </summary>
public interface ILlmClient
{
    Task<Message> CompleteAsync(
        IReadOnlyList<Message> history,
        IReadOnlyList<ToolDefinition> tools,
        CancellationToken ct = default);
}
