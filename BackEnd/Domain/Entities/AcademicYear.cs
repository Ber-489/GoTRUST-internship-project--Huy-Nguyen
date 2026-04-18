namespace EduPay.Domain.Entities;

/// Academic year (e.g. 2025-2026). Used by multiple screens (filters, data declarations).
public sealed class AcademicYear : BaseEntity
{
    public Guid SchoolId { get; set; }
    /// Display name shown in UI (format YYYY-YYYY).
    public string Name { get; set; } = string.Empty;

    /// Optional description for admins.
    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    /// Marks the currently active academic year.
    public bool IsCurrent { get; set; }
}
