using WebApi.DTOs.Responses;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Services;

public class ChargerService(EnergyMixDbContext dbContext)
{
    public Task<List<ChargerResponse>> GetChargersAsync()
    {
        return dbContext.Chargers.OrderBy(charger => charger.Name)
            .Select(charger => new ChargerResponse(charger.Id, charger.Name, charger.Location)).ToListAsync();
    }
}
