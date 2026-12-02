namespace Domain.Filters;

public class PositionFilter : PaginationParameters
{
    public string? Title { get; set; }
    public bool? IsActive { get; set; }
}
