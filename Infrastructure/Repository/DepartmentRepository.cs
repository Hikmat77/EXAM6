using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class DepartmentRepository(AppDbContext appDbContext) : IDepartmentRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddDepartmentAsync(Department department)
    {
        await _context.Departments.AddAsync(department);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        var department = await _context.Departments.FirstOrDefaultAsync(x => x.Id == id);
        if (department is null)
        {
            return false;
        }
        if (await _context.Employees.AnyAsync(x => x.DepartmentId == id))
            return false;

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Department?> GetDepartmentAsync(int id)
    {
        return await _context.Departments.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
    }

    public async Task<PagedResult<Department>> GetDepartmentsAsync(DepartmentFilter filter)
    {
        var query = _context.Departments.AsNoTracking()
            .Where(x => x.IsActive == (filter.IsActive ?? true));
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Name, $"%{name}%"));
        }
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.Id).Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Department>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> DeactivateDepartmentAsync(int id)
    {
        var department = await _context.Departments.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (department is null) return false;
        department.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateDepartmentAsync(Department department)
    {
        var existingDepartment = await _context.Departments.FirstOrDefaultAsync(x => x.Id == department.Id && x.IsActive);
        if (existingDepartment is null)
        {
            return false;
        }

        existingDepartment.Name = department.Name;
        existingDepartment.Description = department.Description;
        await _context.SaveChangesAsync();
        return true;
    }
}