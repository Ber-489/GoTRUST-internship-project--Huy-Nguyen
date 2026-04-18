namespace EduPay.Application.Features.Reports.Commands
{
    /// Command dùng để export báo cáo (PDF, Excel, Word)
    public class ExportReportCommand : IRequest<byte[]>
    {
        /// Loại báo cáo (students, teachers, classes)
        public string ReportType { get; set; } = default!;

        /// Định dạng export (pdf, excel, word)
        public string Format { get; set; } = default!;

        /// Bộ lọc theo năm học
        public Guid? AcademicYearId { get; set; }

        /// Bộ lọc theo khối
        public Guid? GradeId { get; set; }

        /// Bộ lọc theo lớp
        public Guid? ClassId { get; set; }

        /// Trạng thái học sinh (đang học, nghỉ...)
        public string? Status { get; set; }
    }
}