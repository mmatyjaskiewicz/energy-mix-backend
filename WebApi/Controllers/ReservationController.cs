using Application.DTOs.Responses;
using Application.Exceptions;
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
    public async Task<ActionResult<ReservationResponse>> CreateReservation(CreateReservationRequest request)
    {
        var reservation = await reservationService.CreateReservationAsync(GetUserId(), request.ChargerId, request.StartsAt, request.Hours);
        return StatusCode(StatusCodes.Status201Created, reservation);
    }

    [HttpGet]
    public async Task<ActionResult<List<ReservationResponse>>> GetReservations()
    {
        return Ok(await reservationService.GetReservationsByUserIdAsync(GetUserId()));
    }

    [HttpDelete("{id:guid}")]
    [EnableRateLimiting(RateLimitingExtensions.ReservationWritePolicy)]
    public async Task<IActionResult> DeleteReservation(Guid id)
    {
        await reservationService.DeleteReservationAsync(id, GetUserId());
        return NoContent();
    }

    private Guid GetUserId()
    {
        if (!Guid.TryParse(User.FindFirst("userId")?.Value, out var userId)) throw new UnauthorizedException("Invalid user session.");
        return userId;
    }
}
