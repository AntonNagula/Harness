using System.Text;
using System.Text.Json;
using Harness.Models;
using Harness.Tools.Interfaces;

namespace Harness.Tools.FileTools;

public sealed class ListDirTool : ITool
{
    private readonly Workspace _ws;

    public ListDirTool(Workspace ws)
    {
        _ws = ws;
    }

    public ToolDefinition Definition { get; } = new(
        "list_dir",
        "List files and directories (one level) in a workspace directory. Directories end with '/'.",
        Args.Schema("""
                    {"type":"object","properties":{"path":{"type":"string","description":"Defaults to the workspace root"}}}
                    """));

    public Task<string> ExecuteAsync(JsonElement arguments, CancellationToken ct)
    {
        var path = _ws.Resolve(Args.Optional(arguments, "path") ?? ".");
        if (!Directory.Exists(path))
        {
            throw new ToolException($"Directory not found: {_ws.Relative(path)}");
        }

        var sb = new StringBuilder();
        var directories = Directory.EnumerateFiles(path)
            .Order()
            .ToArray();

        foreach (var dir in directories)
        {
            sb.Append(Path.GetFileName(dir)).Append('/').AppendLine();
        }

        var files = Directory.EnumerateFiles(path)
            .Order()
            .ToArray();

        foreach (var file in files)
        {
            sb.AppendLine(Path.GetFileName(file));
        }

        return Task.FromResult(sb.Length == 0 ? "(empty)" : sb.ToString());
    }
}