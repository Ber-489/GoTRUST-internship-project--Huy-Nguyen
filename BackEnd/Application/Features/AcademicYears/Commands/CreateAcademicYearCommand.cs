namespace EduPay.Application.Features.AcademicYears.Commands;

public sealed class CreateAcademicYearCommand : IRequest<AcademicYearDto>
{
    public Guid SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }
}
