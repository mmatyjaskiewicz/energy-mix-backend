using System.Text.Json.Serialization;

namespace Infrastructure.DTOs.External;

public class GenerationResponse
{
    [JsonPropertyName("data"), JsonRequired]
    public List<GenerationInterval> Intervals { get; set; } = new();
}
