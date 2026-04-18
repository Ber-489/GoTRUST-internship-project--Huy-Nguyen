namespace EduPay.Application.Features.Reports.Queries;

/// Query lấy báo cáo danh sách giáo viên
public class GetTeacherReportQuery : IRequest<List<TeacherReportDto>>
{
    /// Tìm kiếm theo tên hoặc mã giáo viên
    public string? Search { get; set; }

    /// Lọc theo tổ bộ môn
    public string? Department { get; set; }

    /// Lọc theo trạng thái (Đang làm việc / Đã nghỉ)
    public bool? IsActive { get; set; }
}