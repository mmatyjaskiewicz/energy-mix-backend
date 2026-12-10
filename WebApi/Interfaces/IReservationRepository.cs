using Domain.Entities;

namespace WebApi.Interfaces;

public interface IReservationRepository
{
    public Task<ReservationCreationResult> CreateReservationAsync(ReservationEntity reservation);
    public Task<List<ReservationEntity>> GetReservationsByUserIdAsync(Guid userId);
    public Task<bool> DeleteReservationAsync(Guid reservationId, Guid userId);
}

public enum ReservationCreationResult
{
    Created,
    ChargerNotFound,
    TimeConflict
}
