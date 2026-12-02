using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class EmployeeRepository(AppDbContext appDbContext) : IEmployeeRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<PagedResult<Employee>> GetEmployeesAsync(EmployeeFilter filter)
    {
        var query = _context.Employees
            .AsNoTracking()
            .Include(employee => employee.Department)
            .Include(employee => employee.Position)
            .Where(employee => employee.IsActive == (filter.IsActive ?? true) &&
                employee.Department!.IsActive && employee.Position!.IsActive);
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(employee =>
                EF.Functions.ILike(employee.FirstName, $"%{name}%") ||
                EF.Functions.ILike(employee.LastName, $"%{name}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            var email = filter.Email.Trim();
            query = query.Where(employee => EF.Functions.ILike(employee.Email, $"%{email}%"));
        }
        if (filter.DepartmentId.HasValue)
            query = query.Where(employee => employee.DepartmentId == filter.DepartmentId.Value);
        if (filter.PositionId.HasValue)
            query = query.Where(employee => employee.PositionId == filter.PositionId.Value);

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(employee => employee.Id)
            .Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Employee>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Employee?> GetEmployeeAsync(int id)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(employee => employee.Department)
            .Include(employee => employee.Position)
            .FirstOrDefaultAsync(employee => employee.Id == id && employee.IsActive &&
                employee.Department!.IsActive && employee.Position!.IsActive);
    }

    public async Task<bool> AddEmployeeAsync(Employee employee)
    {
        if (!await _context.Departments.AnyAsync(x => x.Id == employee.DepartmentId && x.IsActive) ||
            !await _context.Positions.AnyAsync(x => x.Id == employee.PositionId && x.IsActive))
            return false;

        await _context.Employees.AddAsync(employee);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateEmployeeAsync(Employee employee)
    {
        var existingEmployee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == employee.Id && x.IsActive);
        if (existingEmployee is null)
        {
            return false;
        }
        if (!await _context.Departments.AnyAsync(x => x.Id == employee.DepartmentId && x.IsActive) ||
            !await _context.Positions.AnyAsync(x => x.Id == employee.PositionId && x.IsActive))
            return false;

        existingEmployee.FirstName = employee.FirstName;
        existingEmployee.LastName = employee.LastName;
        existingEmployee.Email = employee.Email;
        existingEmployee.Phone = employee.Phone;
        existingEmployee.HireDate = employee.HireDate;
        existingEmployee.Salary = employee.Salary;
        existingEmployee.DepartmentId = employee.DepartmentId;
        existingEmployee.PositionId = employee.PositionId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TerminateEmployeeAsync(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (employee is null)
        {
            return false;
        }

        employee.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<bool> DeactivateEmployeeAsync(int id) => TerminateEmployeeAsync(id);

    public async Task<List<LeaveRequest>> GetEmployeeLeaveRequestsAsync(int employeeId)
    {
        return await _context.LeaveRequests
            .AsNoTracking()
            .Where(leaveRequest => leaveRequest.EmployeeId == employeeId && leaveRequest.IsActive)
            .ToListAsync();
    }
}