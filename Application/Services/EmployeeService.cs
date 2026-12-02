using System.Net;
using Application.DTOs.employees;
using Application.DTOs.leaverequests;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class EmployeeService(IEmployeeRepository repository, IPositionRepository positionRepository)
    : IEmployeeService
{
    public async Task<ApiResponse<PagedResponse<EmployeeDto>>> GetEmployeesAsync(EmployeeFilter filter)
    {
        var result = await repository.GetEmployeesAsync(filter);
        return ApiResponse<PagedResponse<EmployeeDto>>.SuccessResponse(new PagedResponse<EmployeeDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        }, "List of employees.");
    }

    public async Task<ApiResponse<EmployeeDto>> GetEmployeeAsync(int id)
    {
        var employee = await repository.GetEmployeeAsync(id);
        return employee is null
            ? ApiResponse<EmployeeDto>.FailureResponse("Employee not found.", HttpStatusCode.NotFound)
            : ApiResponse<EmployeeDto>.SuccessResponse(ToDto(employee), "Employee with given id.");
    }

    public async Task<ApiResponse<bool>> AddEmployeeAsync(CreateEmployeeDto dto)
    {
        var position = await positionRepository.GetPositionAsync(dto.PositionId);
        if (position is null)
            return ApiResponse<bool>.FailureResponse("Active position not found.", HttpStatusCode.NotFound);
        if (dto.Salary < position.MinSalary || dto.Salary > position.MaxSalary)
            return ApiResponse<bool>.FailureResponse(
                "Employee salary must be within the position's salary range.", HttpStatusCode.BadRequest);

        var added = await repository.AddEmployeeAsync(new Employee
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone?.Trim() ?? string.Empty,
            HireDate = dto.HireDate,
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId,
            PositionId = dto.PositionId,
            IsActive = true
        });
        return added
            ? ApiResponse<bool>.SuccessResponse(true, "Added!", HttpStatusCode.Created)
            : ApiResponse<bool>.FailureResponse("Employee could not be added.", HttpStatusCode.BadRequest);
    }

    public async Task<ApiResponse<bool>> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto)
    {
        var position = await positionRepository.GetPositionAsync(dto.PositionId);
        if (position is null)
            return ApiResponse<bool>.FailureResponse("Active position not found.", HttpStatusCode.NotFound);
        if (dto.Salary < position.MinSalary || dto.Salary > position.MaxSalary)
            return ApiResponse<bool>.FailureResponse(
                "Employee salary must be within the position's salary range.", HttpStatusCode.BadRequest);

        var updated = await repository.UpdateEmployeeAsync(new Employee
        {
            Id = id,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone?.Trim() ?? string.Empty,
            HireDate = dto.HireDate,
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId,
            PositionId = dto.PositionId
        });
        return updated
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Employee not found.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<bool>> TerminateEmployeeAsync(int id) => await SetEmployeeInactiveAsync(id);

    public async Task<ApiResponse<bool>> DeactivateEmployeeAsync(int id) => await SetEmployeeInactiveAsync(id);

    public async Task<ApiResponse<List<LeaveRequestDto>>> GetEmployeeLeaveRequestsAsync(int id)
    {
        if (await repository.GetEmployeeAsync(id) is null)
            return ApiResponse<List<LeaveRequestDto>>.FailureResponse("Employee not found.", HttpStatusCode.NotFound);
        var requests = await repository.GetEmployeeLeaveRequestsAsync(id);
        var result = requests.Select(request => new LeaveRequestDto
        {
            Id = request.Id,
            EmployeeId = request.EmployeeId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason,
            Status = request.Status,
            LeaveType = request.LeaveType,
            CreatedAt = request.CreatedAt,
            IsActive = request.IsActive
        }).ToList();
        return ApiResponse<List<LeaveRequestDto>>.SuccessResponse(result, "List of employee leave requests.");
    }

    private async Task<ApiResponse<bool>> SetEmployeeInactiveAsync(int id)
    {
        var changed = await repository.DeactivateEmployeeAsync(id);
        return changed
            ? ApiResponse<bool>.SuccessResponse(true, "Employee deactivated.")
            : ApiResponse<bool>.FailureResponse("Employee not found or already inactive.", HttpStatusCode.NotFound);
    }

    private static EmployeeDto ToDto(Employee employee) => new()
    {
        Id = employee.Id,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        Email = employee.Email,
        Phone = employee.Phone,
        HireDate = employee.HireDate,
        Salary = employee.Salary,
        IsActive = employee.IsActive,
        DepartmentId = employee.DepartmentId,
        DepartmentName = employee.Department?.Name ?? string.Empty,
        PositionId = employee.PositionId,
        PositionTitle = employee.Position?.Title ?? string.Empty
    };
}
