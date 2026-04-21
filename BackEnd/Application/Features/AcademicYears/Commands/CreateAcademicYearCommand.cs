namespace EduPay.Application.Features.AcademicYears.Commands;

public sealed class CreateAcademicYearCommand : IRequest<AcademicYearDto>
{
    /// <summary>Id cơ sở (<c>Branches</c>) đang chọn; khi có thì năm học thuộc tenant <c>Branch.SchoolId</c>.</summary>
    public Guid? BranchId { get; set; }

    /// <summary>Id hệ thống trường (tenant, bảng <c>Schools</c>) khi không gửi <see cref="BranchId"/>.</summary>
    public Guid SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }
}
