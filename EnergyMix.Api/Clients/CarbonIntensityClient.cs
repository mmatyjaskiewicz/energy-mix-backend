using System.Text.Json;
using EnergyMix.Api.DTOs.External;
using EnergyMix.Api.Exceptions;
using EnergyMix.Api.Interfaces;

namespace EnergyMix.Api.Clients;

public class CarbonIntensityClient(HttpClient httpClient) : ICarbonIntensityClient
{
    public async Task<GenerationResponse> GetCarbonIntensityDataAsync(DateTime from, DateTime to)
    {
        var fromString = from.ToString("yyyy-MM-ddTHH:mmZ");
        var toString = to.ToString("yyyy-MM-ddTHH:mmZ");
        
        var url = $"generation/{fromString}/{toString}";
        
        try
        {
            using var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalApiException("Carbon Intensity API is unavailable.");
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<GenerationResponse>(json, new JsonSerializerOptions { WriteIndented = true });

            return result ?? new GenerationResponse();
        }
        catch (HttpRequestException)
        {
            throw new ExternalApiException("Carbon Intensity API could not be reached.");
        }
        catch (OperationCanceledException)
        {
            throw new ExternalApiException("Carbon Intensity API request timed out.");
        }
    }
}
