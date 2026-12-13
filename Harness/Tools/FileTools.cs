using System.Text;
using System.Text.Json;
using Harness.Llm;
using Harness.Models;
using Harness.Tools.Interfaces;

namespace Harness.Tools;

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
        if (!File.Exists(path)) throw new ToolException($"File not found: {_ws.Relative(path)}");
        return await File.ReadAllTextAsync(path, ct);
    }
}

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
        return $"Wrote {content.Length} chars to {_ws.Relative(path)}";
    }
}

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
        if (!Directory.Exists(path)) throw new ToolException($"Directory not found: {_ws.Relative(path)}");

        var sb = new StringBuilder();
        foreach (var dir in Directory.EnumerateDirectories(path).Order())
            sb.Append(Path.GetFileName(dir)).Append('/').AppendLine();
        foreach (var file in Directory.EnumerateFiles(path).Order())
            sb.AppendLine(Path.GetFileName(file));
        return Task.FromResult(sb.Length == 0 ? "(empty)" : sb.ToString());
    }
}
