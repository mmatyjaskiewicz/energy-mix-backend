using Application.DTOs.Responses;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ReservationService(IReservationRepository reservationRepository)
{
    public async Task<ReservationResponse> CreateReservationAsync(Guid userId, Guid chargerId, DateTime startsAt, int hours)
    {
        if (chargerId == Guid.Empty) throw new BadRequestException("Charger ID is required.");
        if (hours is < 1 or > 6) throw new BadRequestException("Hours must be between 1 and 6.");
        if (startsAt.Kind == DateTimeKind.Unspecified) throw new BadRequestException("Start time must include a UTC offset.");

        var startsAtUtc = startsAt.ToUniversalTime();
        if (startsAtUtc <= DateTime.UtcNow) throw new BadRequestException("Start time must be in the future.");
        if (startsAtUtc >= DateTime.MaxValue.AddHours(-hours)) throw new BadRequestException("End time is outside the supported range.");

        var reservation = new ReservationEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ChargerId = chargerId,
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = startsAtUtc.AddHours(hours)
        };

        var result = await reservationRepository.CreateReservationAsync(reservation);
        return result switch
        {
            ReservationCreationResult.Created => ToResponse(reservation),
            ReservationCreationResult.ChargerNotFound => throw new NotFoundException("Charger not found."),
            ReservationCreationResult.TimeConflict => throw new ConflictException("Charger is already reserved for this time."),
            _ => throw new InvalidOperationException("Unexpected reservation creation result.")
        };
    }

    public async Task<List<ReservationResponse>> GetReservationsByUserIdAsync(Guid userId)
    {
        var reservations = await reservationRepository.GetReservationsByUserIdAsync(userId);
        return reservations.Select(ToResponse).ToList();
    }

    public async Task DeleteReservationAsync(Guid reservationId, Guid userId)
    {
        if (!await reservationRepository.DeleteReservationAsync(reservationId, userId)) throw new NotFoundException("Reservation not found.");
    }

    private static ReservationResponse ToResponse(ReservationEntity reservation)
    {
        return new ReservationResponse(reservation.Id, reservation.ChargerId, reservation.StartsAtUtc, reservation.EndsAtUtc);
    }
}
