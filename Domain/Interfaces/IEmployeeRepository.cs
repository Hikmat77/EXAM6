using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<PagedResult<Employee>> GetEmployeesAsync(EmployeeFilter filter);
    Task<Employee?> GetEmployeeAsync(int id);
    Task<bool> AddEmployeeAsync(Employee employee);
    Task<bool> UpdateEmployeeAsync(Employee employee);
    Task<bool> TerminateEmployeeAsync(int id);
    Task<bool> DeactivateEmployeeAsync(int id);
    Task<List<LeaveRequest>> GetEmployeeLeaveRequestsAsync(int employeeId);
}