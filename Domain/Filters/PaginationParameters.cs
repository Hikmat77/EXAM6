using System.ComponentModel.DataAnnotations;

namespace Domain.Filters;

public class PaginationParameters
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public int Skip => (int)Math.Min((long)(PageNumber - 1) * PageSize, int.MaxValue);
}
