using Application.DTOs.Responses;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ReservationService(IReservationRepository reservationRepository)
{
    public async Task<(ReservationCreationResult Result, ReservationResponse? Reservation)> CreateReservationAsync(Guid userId, Guid chargerId, DateTime startsAt, int hours)
    {
        if (chargerId == Guid.Empty) throw new InvalidReservationException("Charger ID is required.");
        if (hours is < 1 or > 6) throw new InvalidHoursException();
        if (startsAt.Kind == DateTimeKind.Unspecified) throw new InvalidReservationException("Start time must include a UTC offset.");

        var startsAtUtc = startsAt.ToUniversalTime();
        if (startsAtUtc <= DateTime.UtcNow) throw new InvalidReservationException("Start time must be in the future.");
        if (startsAtUtc >= DateTime.MaxValue.AddHours(-hours)) throw new InvalidReservationException("End time is outside the supported range.");

        var reservation = new ReservationEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ChargerId = chargerId,
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = startsAtUtc.AddHours(hours)
        };

        var result = await reservationRepository.CreateReservationAsync(reservation);
        return (result, result == ReservationCreationResult.Created ? ToResponse(reservation) : null);
    }

    public async Task<List<ReservationResponse>> GetReservationsByUserIdAsync(Guid userId)
    {
        var reservations = await reservationRepository.GetReservationsByUserIdAsync(userId);
        return reservations.Select(ToResponse).ToList();
    }

    public Task<bool> DeleteReservationAsync(Guid reservationId, Guid userId)
    {
        return reservationRepository.DeleteReservationAsync(reservationId, userId);
    }

    private static ReservationResponse ToResponse(ReservationEntity reservation)
    {
        return new ReservationResponse(reservation.Id, reservation.ChargerId, reservation.StartsAtUtc, reservation.EndsAtUtc);
    }
}
