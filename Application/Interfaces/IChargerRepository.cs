using Domain.Entities;

namespace Application.Interfaces;

public interface IChargerRepository
{
    public Task<List<ChargerEntity>> GetChargersAsync();
}
