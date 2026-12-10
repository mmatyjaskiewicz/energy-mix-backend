using System.Text.Json.Serialization;

namespace WebApi.DTOs.External;

public class GenerationResponse
{
    [JsonPropertyName("data")]
    public List<GenerationInterval> Intervals { get; set; } = new();
}