namespace EduPay.Application.Common.Interfaces;

/// Repository xử lý dữ liệu liên quan đến School và Branch
/// Tuân theo Clean Architecture: chỉ định nghĩa contract, không chứa logic
public interface ISchoolRepository
{
    #region School

    /// Lấy thông tin trường học chính
    Task<School?> GetSchoolAsync(CancellationToken cancellationToken = default);

    /// Kiểm tra mã trường đã tồn tại (trừ Id hiện tại khi update)
    Task<bool> IsSchoolCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);

    /// Cập nhật thông tin trường học
    Task UpdateSchoolAsync(School school, CancellationToken cancellationToken = default);

    #endregion

    #region Branch

    /// Lấy danh sách tất cả cơ sở (branch)
    Task<List<Branch>> GetBranchesAsync(CancellationToken cancellationToken = default);

    /// Lấy thông tin chi tiết 1 cơ sở theo Id
    Task<Branch?> GetBranchByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// Kiểm tra mã cơ sở đã tồn tại (excludeId khi update)
    Task<bool> IsBranchCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);

    /// Kiểm tra cơ sở đang được sử dụng (có lớp học)
    Task<bool> IsBranchInUseAsync(Guid branchId, CancellationToken cancellationToken = default);

    /// Tạo mới cơ sở
    Task AddBranchAsync(Branch branch, CancellationToken cancellationToken = default);

    /// Cập nhật thông tin cơ sở
    Task UpdateBranchAsync(Branch branch, CancellationToken cancellationToken = default);

    /// Xóa cơ sở theo Id
    Task DeleteBranchAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion

    /// Lưu thay đổi xuống database
    /// (Unit of Work pattern - EF Core)
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}