using System.Text.Json;
using Harness.Models;
using Harness.Tools.Interfaces;

namespace Harness.Tools.FileTools;

public sealed class ReadFileTool : ITool
{
    private readonly Workspace _ws;

    public ReadFileTool(Workspace ws)
    {
        _ws = ws;
    }

    public ToolDefinition Definition { get; } = new(
        "read_file",
        "Read a UTF-8 text file from the workspace.",
        Args.Schema("""
                    {"type":"object","properties":{"path":{"type":"string","description":"Path relative to the workspace"}},"required":["path"]}
                    """));

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken ct)
    {
        var path = _ws.Resolve(Args.Required(arguments, "path"));
        if (!File.Exists(path))
        {
            throw new ToolException($"File not found: {_ws.Relative(path)}");
        }

        return await File.ReadAllTextAsync(path, ct);
    }
}