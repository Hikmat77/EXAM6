using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.leaverequests;

public class CreateLeaveRequestDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }
    [EnumDataType(typeof(LeaveType))]
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [Required, StringLength(2000, MinimumLength = 1)]
    public string Reason { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
            yield return new ValidationResult("EndDate must be on or after StartDate.", [nameof(EndDate)]);
    }
}