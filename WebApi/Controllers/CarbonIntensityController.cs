using WebApi.DTOs.Requests;
using Application.Interfaces;
using Application.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebApi.Extensions;

namespace WebApi.Controllers;

[ApiController]
[EnableRateLimiting(RateLimitingExtensions.CarbonIntensityPolicy)]
[Route("api/[controller]")]
public class CarbonIntensityController(ICarbonIntensityService carbonIntensityService) : ControllerBase
{
    [HttpGet("energy-mix")]
    public async Task<ActionResult<List<EnergyMixResponse>>> GetEnergyMix(CancellationToken cancellationToken)
    {
        var result = await carbonIntensityService.GetEnergyMixAsync(3, cancellationToken);

        return Ok(result);
    }

    [HttpPost("charging-window")]
    public async Task<ActionResult<ChargingWindowResponse>> GetChargingWindow([FromBody] GetChargingWindowRequest request, CancellationToken cancellationToken)
    {
        var result = await carbonIntensityService.GetOptimalChargingWindowAsync(request.Hours, cancellationToken);
        return Ok(result);
    }
}
