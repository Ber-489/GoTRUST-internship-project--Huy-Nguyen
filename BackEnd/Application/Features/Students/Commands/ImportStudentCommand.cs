namespace EduPay.Application.Features.Students.Commands
{
    /// Command dùng để import danh sách học sinh từ file Excel/CSV
    public class ImportStudentCommand : IRequest<int>
    {
        /// File upload từ client (Excel hoặc CSV) - dùng khi import trực tiếp từ file
        public IFormFile? File { get; set; }

        /// Danh sách học sinh đã parse sẵn - dùng khi endpoint đã parse file trước
        public List<StudentExcelModel>? Students { get; set; }

        /// Id lớp học (optional - nếu import theo lớp cụ thể)
        public Guid? ClassId { get; set; }

        public Guid? AcademicYearId { get; set; }

        /// Id chi nhánh từ topbar (dùng để giới hạn phạm vi lớp khi import).
        public Guid? BranchId { get; set; }

        /// Id người thực hiện import (log/audit)
        public Guid? CreatedBy { get; set; }

        public ImportStudentCommand() { }

        public ImportStudentCommand(List<StudentExcelModel> students)
        {
            Students = students;
        }
    }
}
