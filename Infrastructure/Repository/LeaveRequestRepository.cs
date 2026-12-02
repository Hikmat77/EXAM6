using Domain.Enums;
using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class LeaveRequestRepository(AppDbContext appDbContext) : ILeaveRequestRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddLeaveRequestAsync(LeaveRequest leaveRequest)
    {
        if (!await _context.Employees.AnyAsync(x => x.Id == leaveRequest.EmployeeId && x.IsActive))
            return false;

        await _context.LeaveRequests.AddAsync(leaveRequest);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PagedResult<LeaveRequest>> GetLeaveRequestsAsync(LeaveRequestFilter filter)
    {
        var query = _context.LeaveRequests
            .AsNoTracking()
            .Include(leaveRequest => leaveRequest.Employee)
            .Where(x => x.Employee != null && x.Employee.IsActive && x.IsActive == (filter.IsActive ?? true))
            .AsQueryable();

        if (filter.Status.HasValue)
            query = query.Where(leaveRequest => leaveRequest.Status == filter.Status.Value);
        if (filter.LeaveType.HasValue)
            query = query.Where(leaveRequest => leaveRequest.LeaveType == filter.LeaveType.Value);
        if (filter.EmployeeId.HasValue)
            query = query.Where(leaveRequest => leaveRequest.EmployeeId == filter.EmployeeId.Value);

        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id).Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<LeaveRequest>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<LeaveRequest?> GetLeaveRequestAsync(int id)
    {
        return await _context.LeaveRequests
            .AsNoTracking()
            .Include(leaveRequest => leaveRequest.Employee)
            .FirstOrDefaultAsync(leaveRequest => leaveRequest.Id == id && leaveRequest.IsActive);
    } 

    public async Task<bool> UpdateStatusAsync(int id, LeaveStatus status)
    {
        var leaveRequest = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (leaveRequest is null)
        {
            return false;
        }

        leaveRequest.Status = status;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateLeaveRequestAsync(int id)
    {
        var request = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (request is null) return false;
        request.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}