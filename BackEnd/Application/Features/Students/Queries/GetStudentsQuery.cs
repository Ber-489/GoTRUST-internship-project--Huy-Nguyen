namespace EduPay.Application.Features.Students.Queries;

/// Query lấy danh sách học sinh (có phân trang + tìm kiếm)
public class GetStudentsQuery : IRequest<PaginationResponse<StudentDto>>
{
    /// Số trang (mặc định = 1)
    public int Page { get; set; } = 1;

    /// Số lượng record mỗi trang (mặc định = 10)
    public int PageSize { get; set; } = 10;

    /// Từ khóa tìm kiếm (tên, mã học sinh, email...)
    public string? Search { get; set; }

    public Guid? AcademicYearId { get; set; }

    public Guid? BranchId { get; set; }

    public string? Status { get; set; }

    public string? ClassName { get; set; }

    public GetStudentsQuery(
        int page,
        int pageSize,
        string? search,
        Guid? academicYearId = null,
        Guid? branchId = null,
        string? status = null,
        string? className = null)
    {
        Page = page;
        PageSize = pageSize;
        Search = search;
        AcademicYearId = academicYearId;
        BranchId = branchId;
        Status = status;
        ClassName = className;
    }

    public GetStudentsQuery() { }
}
