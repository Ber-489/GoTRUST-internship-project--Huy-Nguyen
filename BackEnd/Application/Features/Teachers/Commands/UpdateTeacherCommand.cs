namespace EduPay.Application.Features.Teachers.Commands;

public sealed class UpdateTeacherCommand : IRequest<TeacherDto>
{
    public Guid Id { get; set; }
    public string TeacherCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Department { get; set; }
    public string Status { get; set; } = "Đang làm việc";
    public Guid AcademicYearId { get; set; }
    public Guid BranchId { get; set; }
}
