namespace EnergyMix.Api.DTOs.Responses;

public record ReservationResponse(Guid Id, Guid ChargerId, DateTime StartsAtUtc, DateTime EndsAtUtc);
