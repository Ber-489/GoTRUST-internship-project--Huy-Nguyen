namespace EduPay.Application.Features.Reports.Dtos;

/// DTO báo cáo danh sách học sinh
public class StudentReportDto
{
    public int Index { get; set; }
    public Guid StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string? ParentName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string Status { get; set; } = string.Empty;
}

/// DTO báo cáo danh sách giáo viên
public class TeacherReportDto
{
    public int Index { get; set; }
    public Guid TeacherId { get; set; }
    public string TeacherCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Department { get; set; }
    public string Status { get; set; } = string.Empty;
}

/// DTO báo cáo danh sách lớp học
public class ClassReportDto
{
    public int Index { get; set; }
    public Guid ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string ClassCode { get; set; } = string.Empty;
    public int Grade { get; set; }
    public string? BranchName { get; set; }
    public int StudentCount { get; set; }
}

public sealed class ReportFilterOptionDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class StudentReportFilterOptionsDto
{
    public List<ReportFilterOptionDto> Grades { get; set; } = [];
    public List<ReportFilterOptionDto> Classes { get; set; } = [];
    public List<ReportFilterOptionDto> Statuses { get; set; } = [];
}
