using Application.Models;

namespace Application.Interfaces;

public interface ICarbonIntensityClient
{
    public Task<GenerationResponse> GetCarbonIntensityDataAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
