namespace EduPay.Application.Features.Classes.Commands
{
    /// Command dùng để tạo mới Class (Lớp học)
    public class CreateClassCommand : IRequest<Guid>
    {
        /// Tên lớp (VD: 5A1)
        public string Name { get; set; } = string.Empty;

        /// Mã lớp (unique)
        public string Code { get; set; } = string.Empty;

        /// Khối lớp (1 -> 12)
        public int Grade { get; set; }

        /// Id cơ sở (Branch)
        public Guid BranchId { get; set; }

        public Guid AcademicYearId { get; set; }

        /// Giáo viên chủ nhiệm (optional)
        public Guid? HomeroomTeacherId { get; set; }

        /// Mô tả thêm
        public string? Description { get; set; }
    }
}
