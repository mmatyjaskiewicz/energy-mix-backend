using System.Text.Json.Serialization;

namespace Infrastructure.DTOs.External;

public class GenerationResponse
{
    [JsonPropertyName("data")]
    public List<GenerationInterval> Intervals { get; set; } = new();
}