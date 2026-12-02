using Application.DTOs.employees;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EmployeesController(IEmployeeService service, ILogger<EmployeesController> logger)
    : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetEmployees([FromQuery] EmployeeFilter filter)
    {
        logger.LogInformation("GET api/Employees {date}", DateTime.UtcNow);
        return Respond(await service.GetEmployeesAsync(filter));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        logger.LogInformation("GET api/Employees/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetEmployeeAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddEmployee(CreateEmployeeDto dto)
    {
        logger.LogInformation("POST api/Employees {date}", DateTime.UtcNow);
        return Respond(await service.AddEmployeeAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
    {
        logger.LogInformation("PUT api/Employees/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateEmployeeAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/terminate")]
    public async Task<IActionResult> TerminateEmployee(int id)
    {
        logger.LogInformation("POST api/Employees/{id}/terminate {date}", id, DateTime.UtcNow);
        return Respond(await service.TerminateEmployeeAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateEmployee(int id)
    {
        logger.LogInformation("PATCH api/Employees/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateEmployeeAsync(id));
    }

    [HttpGet("{id:int}/leave-requests")]
    public async Task<IActionResult> GetEmployeeLeaveRequests(int id)
    {
        logger.LogInformation("GET api/Employees/{id}/leave-requests {date}", id, DateTime.UtcNow);
        return Respond(await service.GetEmployeeLeaveRequestsAsync(id));
    }
}
