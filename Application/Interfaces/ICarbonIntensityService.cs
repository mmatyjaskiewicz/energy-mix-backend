using Application.DTOs.Responses;


namespace Application.Interfaces;

public interface ICarbonIntensityService
{
    public Task<List<EnergyMixResponse>> GetEnergyMixAsync(int days, CancellationToken cancellationToken = default);
    public Task<ChargingWindowResponse> GetOptimalChargingWindowAsync(int hours, CancellationToken cancellationToken = default);
}
