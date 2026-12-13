using Harness.Models;
using Harness.Tools.FileTools;
using Harness.Tools.Interfaces;

namespace Harness.Tools;

public sealed class ToolRegistry
{
    private readonly Dictionary<string, ITool> _tools = new(StringComparer.Ordinal);

    public ToolRegistry Add(ITool tool)
    {
        _tools.Add(tool.Definition.Name, tool);
        return this;
    }

    public IReadOnlyList<ToolDefinition> Definitions => _tools.Values.Select(t => t.Definition).ToList();

    public bool TryGet(string name, out ITool tool) => _tools.TryGetValue(name, out tool!);

    public static ToolRegistry Default(Workspace ws) => new ToolRegistry()
        .Add(new ReadFileTool(ws))
        .Add(new WriteFileTool(ws))
        .Add(new ListDirTool(ws))
        .Add(new ShellTool(ws));
}
