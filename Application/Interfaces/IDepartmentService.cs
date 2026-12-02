using System.Net;
using Application.DTOs.departments;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IDepartmentService
{
    Task<ApiResponse<bool>> AddDepartmentAsync(CreateDepartmentDto dto);
    Task<ApiResponse<bool>> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto);
    Task<ApiResponse<bool>> DeleteDepartmentAsync(int id);
    Task<ApiResponse<bool>> DeactivateDepartmentAsync(int id);
    Task<ApiResponse<DepartmentDto>> GetDepartmentAsync(int id);
    Task<ApiResponse<PagedResponse<DepartmentDto>>> GetDepartmentsAsync(DepartmentFilter filter);
}