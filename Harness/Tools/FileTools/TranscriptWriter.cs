using System.Text.Json;
using System.Text.Json.Serialization;
using Harness.Llm;

namespace Harness.Tools.FileTools;

/// <summary>Writes the full conversation transcript to a JSON file.</summary>
public sealed class TranscriptWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string _path;

    public TranscriptWriter()
    {
        _path = "C:\\pet_projects\\tesat\\answers.json";
    }

    public async Task WriteAsync(IReadOnlyList<Message> transcript)
    {
        if (transcript is null)
        {
            return;
        }

        var json = JsonSerializer.Serialize(transcript, JsonOptions);
        await File.WriteAllTextAsync(_path, json);
    }
}