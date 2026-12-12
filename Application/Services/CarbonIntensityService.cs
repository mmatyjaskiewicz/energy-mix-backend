using Application.DTOs.Responses;
using Application.DTOs.Results;
using Application.Exceptions;
using Application.Interfaces;
using Application.Models;

namespace Application.Services;

public class CarbonIntensityService(ICarbonIntensityClient carbonIntensityClient) : ICarbonIntensityService
{
    public async Task<List<EnergyMixResponse>> GetEnergyMixAsync(int days, CancellationToken cancellationToken = default)
    {
        var dailyData = await GetGenerationDataAsync(days, cancellationToken);

        var result = dailyData
            .Select(CalculateEnergyMix)
            .Take(3)
            .ToList();

        return result;
    }
    
    public async Task<ChargingWindowResponse> GetOptimalChargingWindowAsync(int hours, CancellationToken cancellationToken = default)
    {
        if (hours < 1 || hours > 6)
        {
            throw new BadRequestException("Hours must be between 1 and 6.");
        }
        
        var dailyData = await GetGenerationDataAsync(2, cancellationToken);
        
        var intervals = dailyData
            .SelectMany(day => day.Intervals)
            .OrderBy(x => x.From)
            .ToList();
        
        var intervalPercentages = intervals
            .Select(x => new
            {
                Interval = x,
                CleanEnergyPercentage = CalculateCleanEnergyPercentage(x)
            })
            .ToList();
        
        var windowSize = hours * 2;
        
        decimal bestAverage = 0;
        int bestStartIndex = 0;
        var hasBestWindow = false;

        for (var i = 0; i <= intervalPercentages.Count - windowSize; i++)
        {
            if (Enumerable.Range(i, windowSize - 1).Any(offset => intervalPercentages[offset].Interval.To != intervalPercentages[offset + 1].Interval.From)) continue;

            var currentAverage = intervalPercentages
                .Skip(i)
                .Take(windowSize)
                .Average(x => x.CleanEnergyPercentage);

            if (!hasBestWindow || currentAverage > bestAverage)
            {
                bestAverage = currentAverage;
                bestStartIndex = i;
                hasBestWindow = true;
            }
        }

        if (!hasBestWindow) throw new ExternalApiException("The forecast does not contain a complete charging window.");
        
        var startInterval = intervals[bestStartIndex];
        var endInterval = intervals[bestStartIndex + windowSize - 1];

        return new ChargingWindowResponse
        {
            Start = startInterval.From,
            End = endInterval.To,
            AverageCleanEnergyPercentage = Math.Round(bestAverage, 2)
        };
    }
    
    private decimal CalculateCleanEnergyPercentage(GenerationInterval interval)
    {
        var cleanEnergySources = new List<string> { "biomass", "nuclear", "hydro", "solar", "wind" };
        
        var cleanEnergyPercentage = interval.GenerationMix
            .Where(x => cleanEnergySources.Contains(x.Fuel))
            .Sum(x => x.Perc);
        
        return Math.Round(cleanEnergyPercentage, 2);
    }
    
    private EnergyMixResponse CalculateEnergyMix(DailyGenerationData day)
    {
        var mixes = day.Intervals.SelectMany(interval => interval.GenerationMix);
        
        var groupedByFuel = mixes.GroupBy(x => x.Fuel);
        
        var averages = groupedByFuel
            .Select(group => new EnergySourceResponse
            {
                Fuel = group.Key,
                AveragePercentage = Math.Round(group.Average(x => x.Perc),2)
            })
            .ToList();

        var cleanEnergyPercentage = averages
            .Where(x => x.Fuel == "biomass" || x.Fuel == "nuclear" || x.Fuel == "hydro" || x.Fuel == "solar" || x.Fuel == "wind")
            .Sum(x => x.AveragePercentage);
        
        var londonZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
        
        var londonDate = TimeZoneInfo.ConvertTimeFromUtc(day.Intervals.First().From, londonZone);

        return new EnergyMixResponse
        {
            Date = DateOnly.FromDateTime(londonDate),
            Sources = averages,
            CleanEnergyPercentage = Math.Round(cleanEnergyPercentage, 2)
        };
    }
    
    private async Task<List<DailyGenerationData>> GetGenerationDataAsync(int days, CancellationToken cancellationToken)
    {
        var londonZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

        var londonNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, londonZone);

        var startOfDay = londonNow.Date;

        var from = TimeZoneInfo.ConvertTimeToUtc(startOfDay, londonZone);
        
        var to = TimeZoneInfo.ConvertTimeToUtc(startOfDay.AddDays(days), londonZone);
        
        var rawData = await carbonIntensityClient.GetCarbonIntensityDataAsync(from, to, cancellationToken);
        
        return SplitByDay(rawData, from, to);
    }
    
    private List<DailyGenerationData> SplitByDay(GenerationResponse dataToSplit, DateTime from, DateTime to)
    {
        var londonZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

        var groupedByDay = dataToSplit.Intervals
            .Where(interval => interval.From >= from && interval.From < to)
            .OrderBy(interval => interval.From)
            .GroupBy(interval => TimeZoneInfo.ConvertTimeFromUtc(interval.From, londonZone).Date);
        
        var dailyResponses = groupedByDay
            .Select(day => new DailyGenerationData
            {
                Intervals = day.ToList()
            })
            .ToList();
        
        return dailyResponses;
    }
}
