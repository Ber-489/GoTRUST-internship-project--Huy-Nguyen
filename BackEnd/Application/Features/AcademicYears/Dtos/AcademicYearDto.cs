namespace EduPay.Application.Features.AcademicYears.Dtos;

public sealed class AcademicYearDto
{
    public Guid Id { get; set; }
    public Guid SchoolId { get; set; }
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }
}
