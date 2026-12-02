namespace Domain.Filters;

public class DepartmentFilter : PaginationParameters
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
