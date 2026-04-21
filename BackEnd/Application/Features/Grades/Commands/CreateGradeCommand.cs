namespace EduPay.Application.Features.Grades.Commands;

public sealed class CreateGradeCommand : IRequest<GradeDto>
{
    /// <summary>Id cơ sở đang chọn; khối thuộc tenant <c>Branch.SchoolId</c>.</summary>
    public Guid? BranchId { get; set; }

    /// <summary>Tenant (bảng <c>Schools</c>) khi không gửi <see cref="BranchId"/>.</summary>
    public Guid SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "Hoạt động";
    public Guid AcademicYearId { get; set; }
}
