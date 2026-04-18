namespace EduPay.Application.Common.Interfaces;

/// Repository cho Class (quản lý lớp học)
public interface IClassRepository
{
    /// Lấy danh sách lớp (có filter + pagination)
    Task<(IEnumerable<Class> Data, int TotalCount)> GetPagedAsync(
        string? search,
        Guid? gradeId,
        Guid? academicYearId,
        Guid? branchId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// Lấy tất cả lớp (không phân trang)
    Task<IEnumerable<Class>> GetAllAsync(CancellationToken cancellationToken = default);

    /// Lấy lớp theo Id
    Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// Kiểm tra lớp tồn tại
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// Kiểm tra trùng tên lớp
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// Kiểm tra trùng mã lớp theo năm học (có thể loại trừ 1 lớp khi update)
    Task<bool> ExistsByCodeAsync(
        string code,
        Guid? academicYearId,
        Guid? excludeClassId = null,
        CancellationToken cancellationToken = default);

    /// Thêm lớp mới
    Task AddAsync(Class entity, CancellationToken cancellationToken = default);

    /// Thêm nhiều lớp (import CSV)
    Task AddRangeAsync(IEnumerable<Class> entities, CancellationToken cancellationToken = default);

    /// Cập nhật lớp
    Task UpdateAsync(Class entity, CancellationToken cancellationToken = default);

    /// Xóa lớp
    Task DeleteAsync(Class entity, CancellationToken cancellationToken = default);

    /// Lấy danh sách học sinh theo lớp
    Task<IEnumerable<Student>> GetStudentsByClassIdAsync(
        Guid classId,
        CancellationToken cancellationToken = default);

    /// Lưu thay đổi
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
