using System;
using System.ComponentModel.DataAnnotations;

namespace EduPay.Application.Common.Models
{
    /// <summary>
    /// Model dùng để map dữ liệu từ file Excel import học sinh
    /// Lưu ý: Tên property nên trùng với header trong file Excel
    /// </summary>
    public class StudentExcelModel
    {
        /// <summary>
        /// Mã học sinh
        /// </summary>
        [Required]
        public string StudentCode { get; set; } = default!;

        /// <summary>
        /// Họ và tên học sinh
        /// </summary>
        [Required]
        public string FullName { get; set; } = default!;

        /// <summary>
        /// Email
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Giới tính (Male/Female/Other hoặc 0/1 tùy mapping)
        /// </summary>
        [Required]
        public string Gender { get; set; } = default!;

        /// <summary>
        /// Ngày sinh
        /// </summary>
        [Required]
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Tên lớp (dùng để map sang ClassId)
        /// </summary>
        public string? ClassName { get; set; }

        /// <summary>
        /// Mã lớp (ưu tiên để map sang ClassId)
        /// </summary>
        public string? ClassCode { get; set; }

        /// <summary>
        /// Loại học sinh (Ví dụ: Chính thức, Bán trú,...)
        /// </summary>
        public string? StudentType { get; set; }

        /// <summary>
        /// Trạng thái (Hoạt động/Đã nghỉ/...)
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Họ tên phụ huynh
        /// </summary>
        public string? ParentName { get; set; }

        /// <summary>
        /// SĐT phụ huynh
        /// </summary>
        public string? ParentPhone { get; set; }
    }
}
