using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/chargers")]
public class ChargerController(ChargerService chargerService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetChargers()
    {
        return Ok(await chargerService.GetChargersAsync());
    }
}
