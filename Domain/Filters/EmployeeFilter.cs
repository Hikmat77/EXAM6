namespace Domain.Filters;

public class EmployeeFilter : PaginationParameters
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public int? DepartmentId { get; set; }
    public int? PositionId { get; set; }
    public bool? IsActive { get; set; }
}
