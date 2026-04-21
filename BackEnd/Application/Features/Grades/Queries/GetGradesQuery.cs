namespace EduPay.Application.Features.Grades.Queries;

public sealed class GetGradesQuery : IRequest<PaginationResponse<GradeDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public string? Search { get; set; }
    public string? Status { get; set; }
    public Guid? AcademicYearId { get; set; }
    public Guid? SchoolId { get; set; }
    public Guid? BranchId { get; set; }
}
