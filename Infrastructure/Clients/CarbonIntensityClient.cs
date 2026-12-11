using System.Text.Json;
using Application.Exceptions;
using Application.Interfaces;
using Application.Models;
using WireGenerationResponse = Infrastructure.DTOs.External.GenerationResponse;

namespace Infrastructure.Clients;

public class CarbonIntensityClient(HttpClient httpClient) : ICarbonIntensityClient
{
    private const string InvalidDataMessage = "Carbon Intensity API returned invalid data.";

    public async Task<GenerationResponse> GetCarbonIntensityDataAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var fromString = from.ToString("yyyy-MM-ddTHH:mmZ");
        var toString = to.ToString("yyyy-MM-ddTHH:mmZ");
        
        var url = $"generation/{fromString}/{toString}";
        
        try
        {
            using var response = await httpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalApiException("Carbon Intensity API is unavailable.");
            }

            using var content = await response.Content.ReadAsStreamAsync(cancellationToken);
            var result = await JsonSerializer.DeserializeAsync<WireGenerationResponse>(content, cancellationToken: cancellationToken);
            if (result?.Intervals is null || result.Intervals.Any(interval =>
                    interval is null || interval.To <= interval.From || interval.GenerationMix is null ||
                    interval.GenerationMix.Any(mix => mix is null || string.IsNullOrWhiteSpace(mix.Fuel))))
            {
                throw new ExternalApiException(InvalidDataMessage);
            }

            return new GenerationResponse
            {
                Intervals = result.Intervals.Select(interval => new GenerationInterval
                {
                    From = interval.From.UtcDateTime,
                    To = interval.To.UtcDateTime,
                    GenerationMix = interval.GenerationMix.Select(mix => new GenerationMix { Fuel = mix.Fuel, Perc = mix.Perc }).ToList()
                }).ToList()
            };
        }
        catch (HttpRequestException exception)
        {
            throw new ExternalApiException("Carbon Intensity API could not be reached.", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalApiException("Carbon Intensity API request timed out.", exception);
        }
        catch (JsonException exception)
        {
            throw new ExternalApiException(InvalidDataMessage, exception);
        }
    }
}
