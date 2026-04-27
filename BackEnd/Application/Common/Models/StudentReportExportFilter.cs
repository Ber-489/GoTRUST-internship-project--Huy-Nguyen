namespace EduPay.Application.Common.Models;

/// <summary>Lọc export / in báo cáo danh sách học sinh.</summary>
public sealed record StudentReportExportFilter(
    Guid? BranchId = null,
    Guid? AcademicYearId = null,
    Guid? GradeId = null,
    Guid? ClassId = null,
    string? Status = null);
