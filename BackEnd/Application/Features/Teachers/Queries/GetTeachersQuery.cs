namespace EduPay.Application.Features.Teachers.Queries;

public sealed class GetTeachersQuery : IRequest<List<TeacherDto>>
{
    public string? Search { get; set; }
    public Guid? AcademicYearId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? SchoolId { get; set; }
    public string? Status { get; set; }
    public string? Department { get; set; }
}
