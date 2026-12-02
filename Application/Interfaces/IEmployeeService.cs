using Application.DTOs.employees;
using Application.DTOs.leaverequests;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IEmployeeService
{
    Task<ApiResponse<PagedResponse<EmployeeDto>>> GetEmployeesAsync(EmployeeFilter filter);
    Task<ApiResponse<EmployeeDto>> GetEmployeeAsync(int id);
    Task<ApiResponse<bool>> AddEmployeeAsync(CreateEmployeeDto dto);
    Task<ApiResponse<bool>> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto);
    Task<ApiResponse<bool>> TerminateEmployeeAsync(int id);
    Task<ApiResponse<bool>> DeactivateEmployeeAsync(int id);
    Task<ApiResponse<List<LeaveRequestDto>>> GetEmployeeLeaveRequestsAsync(int id);
}