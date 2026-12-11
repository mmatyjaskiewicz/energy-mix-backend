using System.Text.Json.Serialization;

namespace Infrastructure.DTOs.External;

public class GenerationMix
{
    [JsonPropertyName("fuel"), JsonRequired]
    public string Fuel { get; set; } = string.Empty;
    
    [JsonPropertyName("perc"), JsonRequired]
    public decimal Perc { get; set; }
}
