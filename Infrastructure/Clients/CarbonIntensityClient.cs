using System.Text.Json;
using Application.Exceptions;
using Application.Interfaces;
using Application.Models;
using WireGenerationResponse = Infrastructure.DTOs.External.GenerationResponse;

namespace Infrastructure.Clients;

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
            var result = JsonSerializer.Deserialize<WireGenerationResponse>(json, new JsonSerializerOptions { WriteIndented = true });
            if (result is null) return new GenerationResponse();

            return new GenerationResponse
            {
                Intervals = result.Intervals.Select(interval => new GenerationInterval
                {
                    From = interval.From,
                    To = interval.To,
                    GenerationMix = interval.GenerationMix.Select(mix => new GenerationMix { Fuel = mix.Fuel, Perc = mix.Perc }).ToList()
                }).ToList()
            };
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
