namespace WebApi.DTOs.Requests;

public record CreateReservationRequest(Guid ChargerId, DateTime StartsAt, int Hours);
