using EnergyMix.Api.DTOs.Requests;
using EnergyMix.Api.DTOs.Responses;
using EnergyMix.Api.Entities;
using EnergyMix.Api.Exceptions;
using EnergyMix.Api.Interfaces;

namespace EnergyMix.Api.Services;

public class ReservationService(IReservationRepository reservationRepository)
{
    public async Task<(ReservationCreationResult Result, ReservationResponse? Reservation)> CreateReservationAsync(Guid userId, CreateReservationRequest request)
    {
        if (request.ChargerId == Guid.Empty) throw new InvalidReservationException("Charger ID is required.");
        if (request.Hours is < 1 or > 6) throw new InvalidHoursException();
        if (request.StartsAt.Kind == DateTimeKind.Unspecified) throw new InvalidReservationException("Start time must include a UTC offset.");

        var startsAtUtc = request.StartsAt.ToUniversalTime();
        if (startsAtUtc <= DateTime.UtcNow) throw new InvalidReservationException("Start time must be in the future.");
        if (startsAtUtc >= DateTime.MaxValue.AddHours(-request.Hours)) throw new InvalidReservationException("End time is outside the supported range.");

        var reservation = new ReservationEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ChargerId = request.ChargerId,
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = startsAtUtc.AddHours(request.Hours)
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
