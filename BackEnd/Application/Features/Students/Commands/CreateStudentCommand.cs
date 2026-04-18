namespace EduPay.Application.Features.Students.Commands
{
    /// Command dùng để tạo mới học sinh
    public class CreateStudentCommand : IRequest<Guid>
    {
        /// Mã học sinh (unique)
        public string StudentCode { get; set; } = default!;

        /// Họ và tên học sinh
        public string FullName { get; set; } = default!;

        /// Email học sinh (optional)
        public string? Email { get; set; }

        /// Số điện thoại
        public string? PhoneNumber { get; set; }

        /// Giới tính (Nam/Nữ/Khác)
        public string Gender { get; set; } = default!;

        /// Ngày sinh
        public DateTime DateOfBirth { get; set; }

        /// Id lớp học
        public Guid ClassId { get; set; }

        /// Loại học sinh (chính quy, bán trú,...)
        public string StudentType { get; set; } = default!;

        /// Địa chỉ
        public string? Address { get; set; }

        public string? ParentName { get; set; }

        public string? ParentPhone { get; set; }

        /// Trạng thái (Đang học, Nghỉ học,...)
        public string Status { get; set; } = "Active";
    }
}
