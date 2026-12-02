using System.Net;
using Application.DTOs.leaverequests;
using Application.Interfaces;
using Application.Responses;
using Domain.Enums;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class LeaveRequestService(ILeaveRequestRepository repository, IEmployeeRepository employeeRepository)
    : ILeaveRequestService
{
    public async Task<ApiResponse<bool>> AddLeaveRequestAsync(CreateLeaveRequestDto dto)
    {
        if (await employeeRepository.GetEmployeeAsync(dto.EmployeeId) is null)
            return ApiResponse<bool>.FailureResponse("Active employee not found.", HttpStatusCode.NotFound);

        var added = await repository.AddLeaveRequestAsync(new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason.Trim(),
            Status = LeaveStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });
        return added
            ? ApiResponse<bool>.SuccessResponse(true, "Added!", HttpStatusCode.Created)
            : ApiResponse<bool>.FailureResponse("Leave request could not be added.", HttpStatusCode.BadRequest);
    }

    public async Task<ApiResponse<PagedResponse<LeaveRequestDto>>> GetLeaveRequestsAsync(LeaveRequestFilter filter)
    {
        var requests = await repository.GetLeaveRequestsAsync(filter);
        return ApiResponse<PagedResponse<LeaveRequestDto>>.SuccessResponse(new PagedResponse<LeaveRequestDto>
        {
            Items = requests.Items.Select(ToDto).ToList(),
            PageNumber = requests.PageNumber,
            PageSize = requests.PageSize,
            TotalCount = requests.TotalCount,
            TotalPages = requests.TotalPages
        }, "List of leave requests.");
    }

    public async Task<ApiResponse<bool>> ApproveLeaveRequestAsync(int id) =>
        await SetStatusAsync(id, LeaveStatus.Approved, "Approved!");

    public async Task<ApiResponse<bool>> RejectLeaveRequestAsync(int id) =>
        await SetStatusAsync(id, LeaveStatus.Rejected, "Rejected!");

    public async Task<ApiResponse<bool>> DeactivateLeaveRequestAsync(int id)
    {
        var deactivated = await repository.DeactivateLeaveRequestAsync(id);
        return deactivated
            ? ApiResponse<bool>.SuccessResponse(true, "Leave request deactivated.")
            : ApiResponse<bool>.FailureResponse("Leave request not found or already inactive.", HttpStatusCode.NotFound);
    }

    private async Task<ApiResponse<bool>> SetStatusAsync(int id, LeaveStatus status, string message)
    {
        var request = await repository.GetLeaveRequestAsync(id);
        if (request is null)
            return ApiResponse<bool>.FailureResponse("Leave request not found.", HttpStatusCode.NotFound);
        if (request.Status != LeaveStatus.Pending)
            return ApiResponse<bool>.FailureResponse("Only pending requests can be reviewed.", HttpStatusCode.Conflict);

        var updated = await repository.UpdateStatusAsync(id, status);
        return updated
            ? ApiResponse<bool>.SuccessResponse(true, message)
            : ApiResponse<bool>.FailureResponse("Leave request not found.", HttpStatusCode.NotFound);
    }

    private static LeaveRequestDto ToDto(LeaveRequest request) => new()
    {
        Id = request.Id,
        EmployeeId = request.EmployeeId,
        EmployeeName = request.Employee is null
            ? string.Empty
            : $"{request.Employee.FirstName} {request.Employee.LastName}",
        LeaveType = request.LeaveType,
        StartDate = request.StartDate,
        EndDate = request.EndDate,
        Status = request.Status,
        Reason = request.Reason,
        CreatedAt = request.CreatedAt,
        IsActive = request.IsActive
    };
}
