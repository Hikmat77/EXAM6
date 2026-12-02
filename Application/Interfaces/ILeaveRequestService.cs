using Application.DTOs.leaverequests;
using Application.Responses;
using Domain.Enums;
using Domain.Filters;

namespace Application.Interfaces;

public interface ILeaveRequestService
{
    Task<ApiResponse<bool>> AddLeaveRequestAsync(CreateLeaveRequestDto dto);
    Task<ApiResponse<PagedResponse<LeaveRequestDto>>> GetLeaveRequestsAsync(LeaveRequestFilter filter);
    Task<ApiResponse<bool>> ApproveLeaveRequestAsync(int id);
    Task<ApiResponse<bool>> RejectLeaveRequestAsync(int id);
    Task<ApiResponse<bool>> DeactivateLeaveRequestAsync(int id);
}