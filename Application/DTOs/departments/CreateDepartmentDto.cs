using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.departments;

public class CreateDepartmentDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;
}