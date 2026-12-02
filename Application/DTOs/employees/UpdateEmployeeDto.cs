using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.employees;

public class UpdateEmployeeDto
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;
    [StringLength(50)]
    public string? Phone { get; set; }
    public DateTime HireDate { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Salary { get; set; }
    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }
    [Range(1, int.MaxValue)]
    public int PositionId { get; set; }
}