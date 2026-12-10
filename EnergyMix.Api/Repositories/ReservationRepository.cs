using System.Data;
using EnergyMix.Api.Entities;
using EnergyMix.Api.Interfaces;
using EnergyMix.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnergyMix.Api.Repositories;

public class ReservationRepository(EnergyMixDbContext dbContext) : IReservationRepository
{
    public async Task<ReservationCreationResult> CreateReservationAsync(ReservationEntity reservation)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        var chargerIds = await dbContext.Database
            .SqlQuery<Guid>($"SELECT \"Id\" AS \"Value\" FROM chargers WHERE \"Id\" = {reservation.ChargerId} FOR UPDATE").ToListAsync();
        if (chargerIds.Count == 0) return ReservationCreationResult.ChargerNotFound;

        var hasConflict = await dbContext.Reservations.AnyAsync(existing => existing.ChargerId == reservation.ChargerId
            && existing.StartsAtUtc < reservation.EndsAtUtc && existing.EndsAtUtc > reservation.StartsAtUtc);
        if (hasConflict) return ReservationCreationResult.TimeConflict;

        dbContext.Reservations.Add(reservation);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
        return ReservationCreationResult.Created;
    }

    public Task<List<ReservationEntity>> GetReservationsByUserIdAsync(Guid userId)
    {
        return dbContext.Reservations.AsNoTracking().Where(reservation => reservation.UserId == userId)
            .OrderBy(reservation => reservation.StartsAtUtc).ToListAsync();
    }

    public async Task<bool> DeleteReservationAsync(Guid reservationId, Guid userId)
    {
        var deletedCount = await dbContext.Reservations.Where(reservation => reservation.Id == reservationId && reservation.UserId == userId).ExecuteDeleteAsync();
        return deletedCount > 0;
    }
}
