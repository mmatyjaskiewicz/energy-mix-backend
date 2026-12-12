using Application.Models;
using Application.Exceptions;
using Application.Interfaces;
using Application.Services;
using Moq;

namespace UnitTests.Services;

public class CarbonIntensityServiceTests
{
    [Fact]
    public async Task GetOptimalChargingWindowAsync_ShouldRejectHoursOutsideRange()
    {
        // Arrange
        var clientMock = new Mock<ICarbonIntensityClient>();

        var service = new CarbonIntensityService(clientMock.Object);

        // Act and Assert
        await Assert.ThrowsAsync<BadRequestException>(() => service.GetOptimalChargingWindowAsync(0));
    }
    
    [Fact]
    public async Task GetOptimalChargingWindowAsync_ShouldReturnBestChargingWindow()
    {
    // Arrange
    var start = GetTodayStartUtc();

    var response = new GenerationResponse
    {
        Intervals =
        [
            new GenerationInterval
            {
                From = start,
                To = start.AddMinutes(30),
                GenerationMix =
                [
                    new GenerationMix { Fuel = "wind", Perc = 10 },
                    new GenerationMix { Fuel = "gas", Perc = 90 }
                ]
            },
            new GenerationInterval
            {
                From = start.AddMinutes(30),
                To = start.AddHours(1),
                GenerationMix =
                [
                    new GenerationMix { Fuel = "wind", Perc = 20 },
                    new GenerationMix { Fuel = "gas", Perc = 80 }
                ]
            },
            new GenerationInterval
            {
                From = start.AddHours(1),
                To = start.AddHours(1).AddMinutes(30),
                GenerationMix =
                [
                    new GenerationMix { Fuel = "wind", Perc = 90 },
                    new GenerationMix { Fuel = "gas", Perc = 10 }
                ]
            },
            new GenerationInterval
            {
                From = start.AddHours(1).AddMinutes(30),
                To = start.AddHours(2),
                GenerationMix =
                [
                    new GenerationMix { Fuel = "wind", Perc = 95 },
                    new GenerationMix { Fuel = "gas", Perc = 5 }
                ]
            }
        ]
    };

    var clientMock = new Mock<ICarbonIntensityClient>();

    clientMock
        .Setup(x => x.GetCarbonIntensityDataAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
        .ReturnsAsync(response);

    var service = new CarbonIntensityService(clientMock.Object);

    // Act
    var result = await service.GetOptimalChargingWindowAsync(1);

    // Assert
    Assert.Equal(start.AddHours(1), result.Start);
    Assert.Equal(start.AddHours(2), result.End);
    Assert.Equal(92.5m, result.AverageCleanEnergyPercentage);
    }

    [Fact]
    public async Task GetEnergyMixAsync_ShouldAverageAvailableIntervals()
    {
        var start = GetTodayStartUtc();
        var response = new GenerationResponse
        {
            Intervals = [
                CreateInterval(start, 30, CreateMix("wind", 20), CreateMix("gas", 80)),
                CreateInterval(start.AddMinutes(30), 30, CreateMix("wind", 40), CreateMix("gas", 60))
            ]
        };
        var service = new CarbonIntensityService(CreateClientMock(response).Object);

        var result = await service.GetEnergyMixAsync(3);
        var day = Assert.Single(result);

        Assert.Equal(30m, day.Sources.Single(source => source.Fuel == "wind").AveragePercentage);
        Assert.Equal(30m, day.CleanEnergyPercentage);
    }

    [Fact]
    public async Task GetEnergyMixAsync_ShouldIgnoreIntervalsBeforeTheRequestedDay()
    {
        var londonZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
        var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, londonZone).Date;
        var yesterdayStart = TimeZoneInfo.ConvertTimeToUtc(today.AddDays(-1), londonZone);
        var todayStart = TimeZoneInfo.ConvertTimeToUtc(today, londonZone);
        var response = new GenerationResponse
        {
            Intervals = [
                CreateInterval(yesterdayStart, 30, CreateMix("wind", 100)),
                CreateInterval(todayStart, 30, CreateMix("wind", 20), CreateMix("gas", 80))
            ]
        };
        var service = new CarbonIntensityService(CreateClientMock(response).Object);

        var result = await service.GetEnergyMixAsync(3);
        var day = Assert.Single(result);

        Assert.Equal(DateOnly.FromDateTime(today), day.Date);
        Assert.Equal(20m, day.CleanEnergyPercentage);
    }

    [Theory, InlineData(1), InlineData(2)]
    public async Task GetOptimalChargingWindowAsync_ShouldRejectIncompleteForecast(int intervalCount)
    {
        var start = GetTodayStartUtc();
        var intervals = new List<GenerationInterval> { CreateInterval(start, 30, CreateMix("wind", 90)) };
        if (intervalCount > 1) intervals.Add(CreateInterval(start.AddHours(1), 30, CreateMix("wind", 95)));

        var service = new CarbonIntensityService(CreateClientMock(new GenerationResponse { Intervals = intervals }).Object);

        await Assert.ThrowsAsync<ExternalApiException>(() => service.GetOptimalChargingWindowAsync(1));
    }

    private static Mock<ICarbonIntensityClient> CreateClientMock(GenerationResponse response)
    {
        var clientMock = new Mock<ICarbonIntensityClient>();
        clientMock.Setup(client => client.GetCarbonIntensityDataAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);
        return clientMock;
    }

    private static DateTime GetTodayStartUtc()
    {
        var londonZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
        var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, londonZone).Date;
        return TimeZoneInfo.ConvertTimeToUtc(today, londonZone);
    }

    private static GenerationInterval CreateInterval(DateTime from, int durationMinutes, params GenerationMix[] generationMix) => new() { From = from, To = from.AddMinutes(durationMinutes), GenerationMix = generationMix.ToList() };

    private static GenerationMix CreateMix(string fuel, decimal percentage) => new() { Fuel = fuel, Perc = percentage };
    

    
}
