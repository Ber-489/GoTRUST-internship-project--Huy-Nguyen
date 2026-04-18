namespace EduPay.Application.Features.Reports.Queries
{
    /// Query lấy danh sách báo cáo theo loại (students, teachers, classes)
    public class GetReportsQuery : IRequest<object>
    {
        public string Type { get; set; } = "students";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public Guid? AcademicYearId { get; set; }
        public Guid? GradeId { get; set; }
        public Guid? ClassId { get; set; }

        public GetReportsQuery() { }

        public GetReportsQuery(string type, int page, int pageSize, string? search, Guid? academicYearId, Guid? gradeId, Guid? classId)
        {
            Type = type;
            Page = page;
            PageSize = pageSize;
            Search = search;
            AcademicYearId = academicYearId;
            GradeId = gradeId;
            ClassId = classId;
        }
    }
}