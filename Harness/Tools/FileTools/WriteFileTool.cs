using System.Text.Json;
using Harness.Models;
using Harness.Tools.Interfaces;

namespace Harness.Tools.FileTools;

public sealed class WriteFileTool : ITool
{
    private readonly Workspace _ws;

    public WriteFileTool(Workspace ws)
    {
        _ws = ws;
    }

    public ToolDefinition Definition { get; } = new(
        "write_file",
        "Create or overwrite a text file in the workspace. Parent directories are created.",
        Args.Schema("""
                    {"type":"object","properties":{"path":{"type":"string"},"content":{"type":"string"}},"required":["path","content"]}
                    """));

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken ct)
    {
        var path = _ws.Resolve(Args.Required(arguments, "path"));
        var content = Args.Required(arguments, "content");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, content, ct);
        var resultText = $"Wrote {content.Length} chars to {_ws.Relative(path)}";
        return resultText;
    }
}