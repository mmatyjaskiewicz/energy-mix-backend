using Application.Exceptions;
using Infrastructure.Clients;
using System.Net;

namespace UnitTests.Clients;

public class CarbonIntensityClientTests
{
    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldWrapHttpRequestException()
    {
        using var httpClient = CreateHttpClient(_ => Task.FromException<HttpResponseMessage>(new HttpRequestException()));
        var client = new CarbonIntensityClient(httpClient);

        var exception = await Assert.ThrowsAsync<ExternalApiException>(() => client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)));

        Assert.Equal("Carbon Intensity API could not be reached.", exception.Message);
    }

    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldWrapTimeoutException()
    {
        using var httpClient = CreateHttpClient(_ => Task.FromException<HttpResponseMessage>(new TaskCanceledException()));
        var client = new CarbonIntensityClient(httpClient);

        var exception = await Assert.ThrowsAsync<ExternalApiException>(() => client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)));

        Assert.Equal("Carbon Intensity API request timed out.", exception.Message);
    }

    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldPropagateCallerCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var requestStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var httpClient = CreateHttpClient(async token =>
        {
            requestStarted.SetResult();
            await Task.Delay(Timeout.Infinite, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var client = new CarbonIntensityClient(httpClient);

        var request = client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1), cancellation.Token);
        await requestStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);
    }

    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldRejectFailedUpstreamStatus()
    {
        using var httpClient = CreateHttpClient(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)));
        var client = new CarbonIntensityClient(httpClient);

        var exception = await Assert.ThrowsAsync<ExternalApiException>(() => client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)));

        Assert.Equal("Carbon Intensity API is unavailable.", exception.Message);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""{"data":null}""")]
    [InlineData("""{"data":[null]}""")]
    [InlineData("""{"data":[{"from":"2026-07-01T10:00Z","to":"2026-07-01T10:30Z","generationmix":null}]}""")]
    [InlineData("""{"data":[{"from":"2026-07-01T10:00Z","to":"2026-07-01T10:30Z","generationmix":[{"fuel":"wind"}]}]}""")]
    public async Task GetCarbonIntensityDataAsync_ShouldRejectInvalidPayload(string json)
    {
        using var httpClient = CreateHttpClient(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) }));
        var client = new CarbonIntensityClient(httpClient);

        var exception = await Assert.ThrowsAsync<ExternalApiException>(() => client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)));

        Assert.Equal("Carbon Intensity API returned invalid data.", exception.Message);
    }

    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldReturnAnEmptyDataset()
    {
        using var httpClient = CreateHttpClient(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"data":[]}""") }));
        var client = new CarbonIntensityClient(httpClient);

        var result = await client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1));

        Assert.Empty(result.Intervals);
    }

    [Fact]
    public async Task GetCarbonIntensityDataAsync_ShouldNormalizeOffsetToUtc()
    {
        const string json = """{"data":[{"from":"2026-07-01T10:00+01:00","to":"2026-07-01T10:30+01:00","generationmix":[{"fuel":"wind","perc":75.5}]}]}""";
        using var httpClient = CreateHttpClient(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) }));
        var client = new CarbonIntensityClient(httpClient);

        var result = await client.GetCarbonIntensityDataAsync(DateTime.UtcNow, DateTime.UtcNow.AddHours(1));

        var interval = Assert.Single(result.Intervals);
        Assert.Equal(new DateTime(2026, 7, 1, 9, 0, 0, DateTimeKind.Utc), interval.From);
        Assert.Equal(new DateTime(2026, 7, 1, 9, 30, 0, DateTimeKind.Utc), interval.To);
        Assert.Equal(DateTimeKind.Utc, interval.From.Kind);
        Assert.Equal("wind", Assert.Single(interval.GenerationMix).Fuel);
    }

    private static HttpClient CreateHttpClient(Func<CancellationToken, Task<HttpResponseMessage>> sendAsync) =>
        new(new StubHttpMessageHandler(sendAsync)) { BaseAddress = new Uri("https://example.test/") };

    private sealed class StubHttpMessageHandler(Func<CancellationToken, Task<HttpResponseMessage>> sendAsync) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => sendAsync(cancellationToken);
    }
}
