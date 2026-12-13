namespace Harness.Models;

public sealed record AgentResult(string? FinalText, int Steps, bool HitStepLimit, IReadOnlyCollection<Message> Transcript);
