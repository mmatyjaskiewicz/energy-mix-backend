using EnergyMix.Api.Clients;
using EnergyMix.Api.Exceptions;

namespace EnergyMix.Tests.Clients;

public class CarbonIntensityClientTests
{
    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldWrapHttpRequestException()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler(() => Task.FromException<HttpResponseMessage>(new HttpRequestException()))) { BaseAddress = new Uri("https://example.test/") };
        var client = new CarbonIntensityClient(httpClient);

        var exception = await Assert.ThrowsAsync<ExternalApiException>(() => client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)));

        Assert.Equal("Carbon Intensity API could not be reached.", exception.Message);
    }

    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldWrapTimeoutException()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler(() => Task.FromException<HttpResponseMessage>(new TaskCanceledException()))) { BaseAddress = new Uri("https://example.test/") };
        var client = new CarbonIntensityClient(httpClient);

        var exception = await Assert.ThrowsAsync<ExternalApiException>(() => client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)));

        Assert.Equal("Carbon Intensity API request timed out.", exception.Message);
    }

    private sealed class StubHttpMessageHandler(Func<Task<HttpResponseMessage>> sendAsync) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => sendAsync();
    }
}
