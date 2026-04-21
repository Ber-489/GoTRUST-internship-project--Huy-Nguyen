namespace EduPay.Application.Common.Models
{
    /// Model dùng để map dữ liệu từ file Excel import học sinh
    /// Lưu ý: Tên property nên trùng với header trong file Excel
    public class StudentExcelModel
    {
        /// Mã học sinh
        [Required]
        public string StudentCode { get; set; } = default!;

        /// Họ và tên học sinh
        [Required]
        public string FullName { get; set; } = default!;

        /// Email
        public string? Email { get; set; }

        /// Số điện thoại
        public string? PhoneNumber { get; set; }

        /// Giới tính (Male/Female/Other hoặc 0/1 tùy mapping)
        [Required]
        public string Gender { get; set; } = default!;

        /// Ngày sinh
        [Required]
        public DateTime DateOfBirth { get; set; }

        /// Tên lớp (dùng để map sang ClassId)
        public string? ClassName { get; set; }

        /// Mã lớp (ưu tiên để map sang ClassId)
        public string? ClassCode { get; set; }

        /// Loại học sinh (Ví dụ: Chính thức, Bán trú,...)
        public string? StudentType { get; set; }

        /// Trạng thái (Hoạt động/Đã nghỉ/...)
        public string? Status { get; set; }

        /// Địa chỉ
        public string? Address { get; set; }

        /// Họ tên phụ huynh
        public string? ParentName { get; set; }

        /// SĐT phụ huynh
        public string? ParentPhone { get; set; }
    }
}
