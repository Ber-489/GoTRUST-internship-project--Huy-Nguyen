namespace EduPay.Application.Features.Reports.Queries
{
    /// Query lấy danh sách báo cáo học sinh (có filter)
    public class GetStudentReportQuery : IRequest<List<StudentReportDto>>
    {
        /// Số trang (pagination)
        public int PageNumber { get; set; } = 1;

        /// Số phần tử mỗi trang
        public int PageSize { get; set; } = 10;

        /// Id năm học
        public Guid? AcademicYearId { get; set; }

        /// Id khối
        public Guid? GradeId { get; set; }

        /// Id lớp
        public Guid? ClassId { get; set; }

        /// Trạng thái học sinh (Đang học, Nghỉ học, Bảo lưu...)
        public string? Status { get; set; }


        /// Từ khóa tìm kiếm (tên, mã học sinh...)

        public string? Search { get; set; }
    }
}