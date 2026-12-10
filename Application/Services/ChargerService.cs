using Application.DTOs.Responses;
using Application.Interfaces;

namespace Application.Services;

public class ChargerService(IChargerRepository chargerRepository)
{
    public async Task<List<ChargerResponse>> GetChargersAsync()
    {
        var chargers = await chargerRepository.GetChargersAsync();
        return chargers.Select(charger => new ChargerResponse(charger.Id, charger.Name, charger.Location)).ToList();
    }
}
