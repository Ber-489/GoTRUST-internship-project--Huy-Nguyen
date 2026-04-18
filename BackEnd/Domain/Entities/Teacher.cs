namespace EduPay.Domain.Entities;

/// Teacher profile shown in "Hồ sơ giáo viên".
public sealed class Teacher : BaseEntity
{
    public string TeacherCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public Guid SchoolId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? AcademicYearId { get; set; }

    public string? Department { get; set; }
    public string Status { get; set; } = "Đang làm việc";
}
