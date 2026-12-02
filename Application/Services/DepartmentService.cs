using System.Net;
using Application.DTOs.departments;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class DepartmentService(
    IDepartmentRepository departmentRepository,
    ILogger<DepartmentService> logger) : IDepartmentService
{
    private readonly IDepartmentRepository _repository = departmentRepository;
    private readonly ILogger<DepartmentService> _logger = logger;

    public async Task<ApiResponse<bool>> AddDepartmentAsync(CreateDepartmentDto dto)
    {
        var added = await _repository.AddDepartmentAsync(new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        return added
            ? ApiResponse<bool>.SuccessResponse(true, "Added!", HttpStatusCode.Created)
            : ApiResponse<bool>.FailureResponse("Department was not added.", HttpStatusCode.InternalServerError);
    }

    public async Task<ApiResponse<bool>> DeleteDepartmentAsync(int id)
    {
        var department = await _repository.GetDepartmentAsync(id);
        if (department is null)
            return ApiResponse<bool>.FailureResponse("Department not found.", HttpStatusCode.NotFound);

        _logger.LogInformation("Hard-deleting department {DepartmentId}", id);
        var deleted = await _repository.DeleteDepartmentAsync(id);
        return deleted
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Department could not be deleted.", HttpStatusCode.Conflict);
    }

    public async Task<ApiResponse<bool>> DeactivateDepartmentAsync(int id)
    {
        var deactivated = await _repository.DeactivateDepartmentAsync(id);
        return deactivated
            ? ApiResponse<bool>.SuccessResponse(true, "Department deactivated.")
            : ApiResponse<bool>.FailureResponse("Department not found or already inactive.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<DepartmentDto>> GetDepartmentAsync(int id)
    {
        var department = await _repository.GetDepartmentAsync(id);
        return department is null
            ? ApiResponse<DepartmentDto>.FailureResponse("Department not found.", HttpStatusCode.NotFound)
            : ApiResponse<DepartmentDto>.SuccessResponse(ToDto(department), "Department with given id.");
    }

    public async Task<ApiResponse<PagedResponse<DepartmentDto>>> GetDepartmentsAsync(DepartmentFilter filter)
    {
        var result = await _repository.GetDepartmentsAsync(filter);
        return ApiResponse<PagedResponse<DepartmentDto>>.SuccessResponse(new PagedResponse<DepartmentDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        }, "List of departments.");
    }

    public async Task<ApiResponse<bool>> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto)
    {
        var updated = await _repository.UpdateDepartmentAsync(new Department
        {
            Id = id,
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim()
        });
        return updated
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Department not found.", HttpStatusCode.NotFound);
    }

    private static DepartmentDto ToDto(Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description,
        CreatedAt = department.CreatedAt,
        IsActive = department.IsActive
    };
}
