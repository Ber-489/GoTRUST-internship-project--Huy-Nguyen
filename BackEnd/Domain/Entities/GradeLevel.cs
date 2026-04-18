namespace EduPay.Domain.Entities;

/// Grade level / "Khối học" (e.g. Khối 1, Khối 2).
public sealed class GradeLevel : BaseEntity
{
    public Guid SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? AcademicYearId { get; set; }

    /// Soft status for filtering in UI ("Hoạt động", "Ngưng hoạt động").
    public string Status { get; set; } = "Hoạt động";
}
