namespace Harness.Constants;

public static class Commands
{
    public const string Usage = """
                                Usage: Harness --script <steps.json> [--workspace <dir>] [--max-steps <n>] [--transcript <out.json>] "<task>"

                                  --script      JSON file with scripted model turns (see scripts/demo.json)
                                  --workspace   Directory the agent may touch (default: ./.harness-workspace)
                                  --max-steps   Max model turns before stopping (default: 20)
                                  --transcript  Write the full conversation as JSON to this file
                                """;
}