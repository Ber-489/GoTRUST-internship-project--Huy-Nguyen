namespace EduPay.Application.Features.Reports.Queries;

public sealed class GetStudentReportFilterOptionsQuery : IRequest<StudentReportFilterOptionsDto>
{
    public Guid? BranchId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? ClassId { get; set; }
}
