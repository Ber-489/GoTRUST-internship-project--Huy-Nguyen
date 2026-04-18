namespace EduPay.Domain.Entities;

/// Lớp học trong hệ thống (ví dụ: 5A1, 3B,...)
public class Class : BaseEntity
{
    /// Tên lớp (VD: 5A1)
    public string Name { get; set; } = string.Empty;

    /// Mã lớp (unique)
    public string Code { get; set; } = string.Empty;

    /// Khối lớp (1 -> 12)
    public int Grade { get; set; }

    /// Id chi nhánh (cơ sở)
    public Guid BranchId { get; set; }

    /// Id năm học áp dụng cho lớp
    public Guid? AcademicYearId { get; set; }

    public AcademicYear? AcademicYear { get; set; }

    /// Navigation tới Branch
    public Branch? Branch { get; set; }

    /// Danh sách học sinh trong lớp
    public ICollection<Student> Students { get; set; } = new List<Student>();

    /// Giáo viên chủ nhiệm (optional)
    public Guid? HomeroomTeacherId { get; set; }

    /// Navigation tới giáo viên chủ nhiệm
    public Teacher? HomeroomTeacher { get; set; }
}
