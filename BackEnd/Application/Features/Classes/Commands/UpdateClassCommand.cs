namespace EduPay.Application.Features.Classes.Commands
{
    /// Command dùng để cập nhật thông tin lớp học
    public class UpdateClassCommand : IRequest<bool>
    {
        /// Id của lớp học cần update
        public Guid Id { get; set; }

        /// Tên lớp (VD: 5A1)
        public string Name { get; set; } = default!;

        /// Mã lớp (unique)
        public string Code { get; set; } = default!;

        /// Khối lớp (1 -> 12)
        public int Grade { get; set; }

        /// Id chi nhánh (cơ sở)
        public Guid BranchId { get; set; }

        public Guid AcademicYearId { get; set; }

        /// Giáo viên chủ nhiệm (optional)
        public Guid? HomeroomTeacherId { get; set; }
    }
}
