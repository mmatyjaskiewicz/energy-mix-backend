using EnergyMix.Api.DTOs.Requests;
using EnergyMix.Api.Interfaces;
using EnergyMix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyMix.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reservations")]
public class ReservationController(ReservationService reservationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateReservation(CreateReservationRequest request)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var (result, reservation) = await reservationService.CreateReservationAsync(userId, request);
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
