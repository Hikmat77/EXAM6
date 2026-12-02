using Application.DTOs.leaverequests;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class LeaveRequestsController(ILeaveRequestService service, ILogger<LeaveRequestsController> logger)
    : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AddLeaveRequest(CreateLeaveRequestDto dto)
    {
        logger.LogInformation("POST api/LeaveRequests {date}", DateTime.UtcNow);
        return Respond(await service.AddLeaveRequestAsync(dto));
    }

    [HttpGet]
    public async Task<IActionResult> GetLeaveRequests([FromQuery] LeaveRequestFilter filter)
    {
        logger.LogInformation("GET api/LeaveRequests {date}", DateTime.UtcNow);
        return Respond(await service.GetLeaveRequestsAsync(filter));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> ApproveLeaveRequest(int id)
    {
        logger.LogInformation("POST api/LeaveRequests/{id}/approve {date}", id, DateTime.UtcNow);
        return Respond(await service.ApproveLeaveRequestAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> RejectLeaveRequest(int id)
    {
        logger.LogInformation("POST api/LeaveRequests/{id}/reject {date}", id, DateTime.UtcNow);
        return Respond(await service.RejectLeaveRequestAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateLeaveRequest(int id)
    {
        logger.LogInformation("PATCH api/LeaveRequests/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateLeaveRequestAsync(id));
    }
}
