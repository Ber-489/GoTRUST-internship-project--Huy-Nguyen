namespace EduPay.Application.Features.Grades.Commands;

public sealed class UpdateGradeCommand : IRequest<GradeDto>
{
    public Guid Id { get; set; }

    public Guid? BranchId { get; set; }

    public Guid SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "Hoạt động";
    public Guid AcademicYearId { get; set; }
}
