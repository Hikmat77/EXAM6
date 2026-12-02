using Application.DTOs.departments;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DepartmentsController(IDepartmentService service, ILogger<DepartmentsController> logger)
    : ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddDepartment(CreateDepartmentDto dto)
    {
        logger.LogInformation("POST api/Departments {date}", DateTime.UtcNow);
        return Respond(await service.AddDepartmentAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDepartment(int id, UpdateDepartmentDto dto)
    {
        logger.LogInformation("PUT api/Departments/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateDepartmentAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        logger.LogInformation("DELETE api/Departments/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.DeleteDepartmentAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateDepartment(int id)
    {
        logger.LogInformation("PATCH api/Departments/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateDepartmentAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDepartment(int id)
    {
        logger.LogInformation("GET api/Departments/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetDepartmentAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetDepartments([FromQuery] DepartmentFilter filter)
    {
        logger.LogInformation("GET api/Departments {date}", DateTime.UtcNow);
        return Respond(await service.GetDepartmentsAsync(filter));
    }
}
