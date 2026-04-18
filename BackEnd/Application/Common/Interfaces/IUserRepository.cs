namespace EduPay.Application.Common.Interfaces;

/// Repository interface for User entity.
/// Định nghĩa các thao tác truy xuất dữ liệu liên quan đến User.
public interface IUserRepository
{
    /// Lấy user theo Id
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// Lấy user theo email
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// Lấy user theo số điện thoại
    Task<User?> GetByPhoneAsync(string phoneNumber, CancellationToken cancellationToken = default);

    /// Kiểm tra user có tồn tại theo email hoặc phone
    Task<bool> ExistsAsync(string emailOrPhone, CancellationToken cancellationToken = default);

    /// Thêm mới user
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    /// Cập nhật thông tin user
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);

    /// Xóa user
    Task DeleteAsync(User user, CancellationToken cancellationToken = default);
}