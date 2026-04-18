namespace EduPay.Application.Common.Interfaces;

// Abstraction cho cache (Redis + MemoryCache).
public interface ICacheService
{
    // Lấy dữ liệu từ cache theo key
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    // Set dữ liệu vào cache với thời gian hết hạn
    Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default);

    // Xóa cache theo key
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    // Kiểm tra key có tồn tại trong cache hay không
    Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);

    // Lấy cache nếu có, nếu không thì gọi factory để tạo dữ liệu rồi cache lại
    // (cache-aside pattern)
    Task<T> GetOrSetAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default);

    // Xóa nhiều key theo pattern (dùng Redis)
    Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default);
}