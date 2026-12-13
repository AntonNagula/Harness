using Harness.Tools.Interfaces;

namespace Harness.Tools;

/// <summary>The directory the agent may touch. All tool paths are resolved inside it.</summary>
public sealed class Workspace
{
    private static readonly StringComparison PathComparison =
        OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    public string Root { get; }

    public Workspace(string root)
    {
        Root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        Directory.CreateDirectory(Root);
    }

    /// <summary>Resolves a model-supplied relative path, refusing anything that escapes the root.</summary>
    public string Resolve(string relativePath)
    {
        var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(Root, relativePath)));
        var inside = full.Equals(Root, PathComparison)
                     || full.StartsWith(Root + Path.DirectorySeparatorChar, PathComparison);

        if (!inside)
        {
            throw new ToolException($"Path '{relativePath}' is outside the workspace.");
        }

        return full;
    }

    public string Relative(string fullPath) => Path.GetRelativePath(Root, fullPath);
}