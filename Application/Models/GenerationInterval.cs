namespace Application.Models;

public class GenerationInterval
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public List<GenerationMix> GenerationMix { get; set; } = new();
}
