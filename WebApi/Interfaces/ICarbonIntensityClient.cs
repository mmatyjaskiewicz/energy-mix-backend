using WebApi.DTOs.External;

namespace WebApi.Interfaces;

public interface ICarbonIntensityClient
{
    public Task<GenerationResponse> GetCarbonIntensityDataAsync(DateTime from, DateTime to);
}