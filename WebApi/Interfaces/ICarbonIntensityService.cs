using WebApi.DTOs.Responses;


namespace WebApi.Interfaces;

public interface ICarbonIntensityService
{
    public Task<List<EnergyMixResponse>> GetEnergyMixAsync(int days);
    public Task<ChargingWindowResponse> GetOptimalChargingWindowAsync(int hours);
}