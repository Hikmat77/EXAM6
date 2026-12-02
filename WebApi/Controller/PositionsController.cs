using Application.DTOs.positions;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PositionsController(IPositionService service, ILogger<PositionsController> logger)
    : ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddPosition(CreatePositionDto dto)
    {
        logger.LogInformation("POST api/Positions {date}", DateTime.UtcNow);
        return Respond(await service.AddPositionAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivatePosition(int id)
    {
        logger.LogInformation("PATCH api/Positions/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivatePositionAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPosition(int id)
    {
        logger.LogInformation("GET api/Positions/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetPositionAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetPositions([FromQuery] PositionFilter filter)
    {
        logger.LogInformation("GET api/Positions {date}", DateTime.UtcNow);
        return Respond(await service.GetPositionsAsync(filter));
    }
}
