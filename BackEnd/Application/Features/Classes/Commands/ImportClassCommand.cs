namespace EduPay.Application.Features.Classes.Commands
{
    /// Command dùng để import danh sách lớp học từ file CSV/Excel
    public class ImportClassCommand : IRequest<int>
    {
        /// File upload từ client (CSV/Excel)
        public IFormFile File { get; set; } = default!;

        /// Id cơ sở (Branch) áp dụng cho các lớp import
        public Guid BranchId { get; set; }

        public Guid AcademicYearId { get; set; }

        /// Id khối học (GradeLevel) áp dụng
        public Guid GradeId { get; set; }
    }
}
