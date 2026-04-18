using MediatR;

namespace EduPay.Application.Features.Students.Commands
{
    /// Command dùng để cập nhật thông tin học sinh
    public class UpdateStudentCommand : IRequest<bool>
    {
        /// Id học sinh cần cập nhật
        public Guid Id { get; set; }

        /// Mã học sinh
        public string StudentCode { get; set; } = string.Empty;

        /// Họ và tên học sinh
        public string FullName { get; set; } = string.Empty;

        /// Email học sinh (optional)
        public string? Email { get; set; }

        /// Số điện thoại (optional)
        public string? PhoneNumber { get; set; }

        /// Giới tính
        public string Gender { get; set; } = string.Empty;

        /// Ngày sinh
        public DateTime DateOfBirth { get; set; }

        /// Id lớp học
        public Guid ClassId { get; set; }

        /// Trạng thái học sinh (Active/Inactive...)
        public string Status { get; set; } = string.Empty;

        /// Loại học sinh (Bán trú, Nội trú, Ngoại trú).
        public string? StudentType { get; set; }

        public string? Address { get; set; }

        public string? ParentName { get; set; }

        public string? ParentPhone { get; set; }

        /// Id người cập nhật (log/audit)
        public Guid? UpdatedBy { get; set; }
    }
}
