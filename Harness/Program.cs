using Harness.Agent;
using Harness.Constants;
using Harness.Llm;
using Harness.Tools;
using Harness.Tools.FileTools;

namespace Harness;

public class Program
{
    internal static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        string? script = "C:\\pet_projects\\net_10\\Harness\\scripts\\demo.json";
        // var transcript = "C:\\pet_projects\\tesat\\answers.json";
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
                //case "--transcript" when i + 1 < args.Length: transcript = args[++i]; break;
                case "-h" or "--help":
                    Console.WriteLine(Commands.Usage);
                    return;

                default: task = args[i]; break;
            }
        }

        if (string.IsNullOrWhiteSpace(script) || string.IsNullOrWhiteSpace(task))
        {
            Console.Error.WriteLine(Commands.Usage);
            return;
        }

        var workspace = new Workspace(workspaceDir);
        var agent = new AgentLoop(
            llm: ScriptedLlmClient.FromFile(script),
            tools: ToolRegistry.Default(workspace),
            options: new AgentOptions { MaxSteps = maxSteps });

        Console.WriteLine($"workspace: {workspace.Root}");
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        var result = await agent.RunAsync(task, cts.Token);

        var transcriptWriter = new TranscriptWriter();
        await transcriptWriter.WriteAsync(result.Transcript.ToArray());

        Console.WriteLine(result.HitStepLimit
            ? $"\n== stopped: step limit ({result.Steps}) reached"
            : $"\n== done in {result.Steps} step(s)");
    }
}