using System.ComponentModel.DataAnnotations;

namespace EduPay.Application.Common.Models
{
    /// <summary>
    /// Model dùng để map dữ liệu từ file CSV khi import lớp học
    /// </summary>
    public class ClassCsvModel
    {
        /// <summary>
        /// Tên lớp (VD: 1A, 5B...)
        /// </summary>
        [Required]
        public string ClassName { get; set; } = string.Empty;

        /// <summary>
        /// Mã lớp (VD: CLS001)
        /// </summary>
        [Required]
        public string ClassCode { get; set; } = string.Empty;

        /// <summary>
        /// Khối lớp (VD: 1, 2, 3...)
        /// </summary>
        [Required]
        public int GradeLevel { get; set; }

        /// <summary>
        /// Tên chi nhánh (cơ sở)
        /// </summary>
        public string? BranchName { get; set; }

        /// <summary>
        /// Tên giáo viên chủ nhiệm
        /// </summary>
        public string? HomeroomTeacherName { get; set; }
    }
}