namespace Domain.Models;

public class Position
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Employee> Employees { get; set; } = [];
}