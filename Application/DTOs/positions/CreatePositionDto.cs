using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.positions;

public class CreatePositionDto : IValidatableObject
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal MinSalary { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal MaxSalary { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MaxSalary < MinSalary)
            yield return new ValidationResult("MaxSalary must be greater than or equal to MinSalary.", [nameof(MaxSalary)]);
    }
}