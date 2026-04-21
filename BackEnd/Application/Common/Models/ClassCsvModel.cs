namespace EduPay.Application.Common.Models
{
    /// Model dùng để map dữ liệu từ file CSV khi import lớp học
    public class ClassCsvModel
    {
        /// Tên lớp (VD: 1A, 5B...)
        [Required]
        public string ClassName { get; set; } = string.Empty;

        /// Mã lớp (VD: CLS001)
        [Required]
        public string ClassCode { get; set; } = string.Empty;

        /// Khối lớp (VD: 1, 2, 3...)
        [Required]
        public int GradeLevel { get; set; }

        /// Tên chi nhánh (cơ sở)
        public string? BranchName { get; set; }

        /// Tên giáo viên chủ nhiệm
        public string? HomeroomTeacherName { get; set; }
    }
}