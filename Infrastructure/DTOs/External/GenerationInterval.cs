using System.Text.Json.Serialization;

namespace Infrastructure.DTOs.External;

public class GenerationInterval
{
    [JsonPropertyName("from"), JsonRequired]
    public DateTimeOffset From { get; set; }
    
    [JsonPropertyName("to"), JsonRequired]
    public DateTimeOffset To { get; set; }
    
    [JsonPropertyName("generationmix"), JsonRequired]
    public List<GenerationMix> GenerationMix { get; set; } = new();
}
