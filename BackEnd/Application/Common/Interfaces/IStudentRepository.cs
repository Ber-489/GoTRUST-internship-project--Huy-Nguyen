namespace EduPay.Application.Common.Interfaces;

/// Repository xử lý nghiệp vụ liên quan đến Student (EF Core sẽ implement ở Infrastructure)
public interface IStudentRepository
{
    #region Query

    /// Lấy danh sách học sinh có phân trang + tìm kiếm
    Task<PaginationResponse<Student>> GetStudentsAsync(
        PaginationRequest request,
        string? search,
        CancellationToken cancellationToken = default);

    /// Lấy danh sách học sinh có phân trang + tìm kiếm (tuple)
    Task<(IEnumerable<Student> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        Guid? academicYearId,
        Guid? branchId,
        string? status,
        string? className,
        CancellationToken cancellationToken = default);

    /// Lấy chi tiết học sinh theo Id
    Task<Student?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// Lấy danh sách học sinh theo danh sách Id
    Task<List<Student>> GetByIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default);

    /// Kiểm tra tồn tại học sinh theo Id
    Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// Kiểm tra tồn tại học sinh theo mã học sinh trong phạm vi chi nhánh/trường đang thao tác.
    Task<bool> ExistsByStudentCodeAsync(
        string studentCode,
        Guid branchId,
        Guid? excludeStudentId = null,
        CancellationToken cancellationToken = default);

    #endregion

    #region Command

    /// Tạo mới học sinh
    Task AddAsync(
        Student student,
        CancellationToken cancellationToken = default);

    /// Cập nhật học sinh
    Task UpdateAsync(
        Student student,
        CancellationToken cancellationToken = default);

    /// Xóa học sinh theo Id
    Task DeleteAsync(
        Student student,
        CancellationToken cancellationToken = default);

    /// Xóa nhiều học sinh (bulk delete)
    Task DeleteRangeAsync(
        List<Student> students,
        CancellationToken cancellationToken = default);

    /// Thêm nhiều học sinh (import từ Excel)
    Task AddRangeAsync(
        List<Student> students,
        CancellationToken cancellationToken = default);

    #endregion

    #region Unit Of Work

    /// Lưu thay đổi xuống DB
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    #endregion
}
