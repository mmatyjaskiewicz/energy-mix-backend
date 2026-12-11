using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebApi.DTOs.Requests;
using WebApi.Extensions;

namespace WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/reservations")]
public class ReservationController(ReservationService reservationService) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting(RateLimitingExtensions.ReservationWritePolicy)]
    public async Task<IActionResult> CreateReservation(CreateReservationRequest request)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var (result, reservation) = await reservationService.CreateReservationAsync(userId, request.ChargerId, request.StartsAt, request.Hours);
        return result switch
        {
            ReservationCreationResult.Created => StatusCode(StatusCodes.Status201Created, reservation),
            ReservationCreationResult.ChargerNotFound => NotFound(new { success = false, error = "Charger not found." }),
            ReservationCreationResult.TimeConflict => Conflict(new { success = false, error = "Charger is already reserved for this time." }),
            _ => throw new InvalidOperationException("Unexpected reservation creation result.")
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetReservations()
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        return Ok(await reservationService.GetReservationsByUserIdAsync(userId));
    }

    [HttpDelete("{id:guid}")]
    [EnableRateLimiting(RateLimitingExtensions.ReservationWritePolicy)]
    public async Task<IActionResult> DeleteReservation(Guid id)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var deleted = await reservationService.DeleteReservationAsync(id, userId);
        return deleted ? NoContent() : NotFound(new { success = false, error = "Reservation not found." });
    }

    private bool TryGetUserId(out Guid userId)
    {
        return Guid.TryParse(User.FindFirst("userId")?.Value, out userId);
    }
}
