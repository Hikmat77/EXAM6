using Domain.Enums;

namespace Domain.Filters;

public class LeaveRequestFilter : PaginationParameters
{
    public LeaveStatus? Status { get; set; }
    public LeaveType? LeaveType { get; set; }
    public int? EmployeeId { get; set; }
    public bool? IsActive { get; set; }
}
