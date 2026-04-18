namespace EduPay.Application.Features.Reports.Queries
{
    /// Query lấy danh sách báo cáo lớp học
    public class GetClassReportQuery : IRequest<List<ClassReportDto>>
    {
        /// Tìm kiếm theo tên lớp
        public string? Search { get; set; }

        /// Lọc theo khối lớp
        public Guid? GradeId { get; set; }

        /// Lọc theo năm học
        public Guid? AcademicYearId { get; set; }

        /// Trang hiện tại
        public int PageNumber { get; set; } = 1;

        /// Số lượng mỗi trang
        public int PageSize { get; set; } = 10;
    }
}