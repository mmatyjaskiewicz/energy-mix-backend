using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ChargerRepository(EnergyMixDbContext dbContext) : IChargerRepository
{
    public Task<List<ChargerEntity>> GetChargersAsync()
    {
        return dbContext.Chargers.AsNoTracking().OrderBy(charger => charger.Name).ToListAsync();
    }
}
