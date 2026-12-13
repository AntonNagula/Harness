using System.Text.Json;
using System.Text.Json.Serialization;
using Harness.Agent;
using Harness.Llm;
using Harness.Tools;

namespace Harness;

public class Program
{
    private const string Usage = """
                                 Usage: Harness --script <steps.json> [--workspace <dir>] [--max-steps <n>] [--transcript <out.json>] "<task>"

                                   --script      JSON file with scripted model turns (see scripts/demo.json)
                                   --workspace   Directory the agent may touch (default: ./.harness-workspace)
                                   --max-steps   Max model turns before stopping (default: 20)
                                   --transcript  Write the full conversation as JSON to this file
                                 """;

    internal static async Task<int> Main(string[] args)
    {
        string? script = "C:\\pet_projects\\net_10\\Harness\\scripts\\demo.json";
        var transcript = "C:\\pet_projects\\tesat\\answers.json";
        var task = "count files";
        var workspaceDir = "C:\\pet_projects\\tesat"; //".harness-workspace";
        var maxSteps = 20;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--script" when i + 1 < args.Length: script = args[++i]; break;
                case "--workspace" when i + 1 < args.Length: workspaceDir = args[++i]; break;
                case "--max-steps" when i + 1 < args.Length: maxSteps = int.Parse(args[++i]); break;
                case "--transcript" when i + 1 < args.Length: transcript = args[++i]; break;
                case "-h" or "--help":
                    Console.WriteLine(Usage);
                    return 0;
                default: task = args[i]; break;
            }
        }

        if (script is null || task is null)
        {
            Console.Error.WriteLine(Usage);
            return 2;
        }

        var workspace = new Workspace(workspaceDir);
        var agent = new AgentLoop(
            llm: ScriptedLlmClient.FromFile(script),
            tools: ToolRegistry.Default(workspace),
            options: new AgentOptions { MaxSteps = maxSteps });

        agent.MessageAdded += Print;

        Console.WriteLine($"workspace: {workspace.Root}");
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        var result = await agent.RunAsync(task, cts.Token);

        if (transcript is not null)
        {
            var json = JsonSerializer.Serialize(result.Transcript, new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new JsonStringEnumConverter() },
            });
            await File.WriteAllTextAsync(transcript, json);
        }

        Console.WriteLine(result.HitStepLimit
            ? $"\n== stopped: step limit ({result.Steps}) reached"
            : $"\n== done in {result.Steps} step(s)");
        return result.HitStepLimit ? 1 : 0;
    }

    private static void Print(Message m)
    {
        switch (m.Role)
        {
            case Role.System:
                break;
            case Role.User:
                Console.WriteLine($"\n[user] {m.Text}");
                break;
            case Role.Assistant:
                if (!string.IsNullOrEmpty(m.Text)) Console.WriteLine($"\n[assistant] {m.Text}");
                foreach (var c in m.ToolCalls ?? [])
                    Console.WriteLine($"  -> {c.Name}({c.Arguments.GetRawText()})");
                break;
            case Role.Tool:
                var r = m.ToolResult!;
                Console.WriteLine($"  <- {(r.IsError ? "ERROR " : "")}{Indent(r.Content)}");
                break;
        }
    }

    private static string Indent(string s) => s.TrimEnd().Replace("\n", "\n     ");
}