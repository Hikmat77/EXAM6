using Domain.Enums;
using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ILeaveRequestRepository
{
    Task<bool> AddLeaveRequestAsync(LeaveRequest leaveRequest);
    Task<PagedResult<LeaveRequest>> GetLeaveRequestsAsync(LeaveRequestFilter filter);
    Task<LeaveRequest?> GetLeaveRequestAsync(int id);
    Task<bool> UpdateStatusAsync(int id, LeaveStatus status);
    Task<bool> DeactivateLeaveRequestAsync(int id);
}