namespace EduPay.Infrastructure.Services;

/// CacheService sử dụng kết hợp Redis (Distributed Cache) + Memory Cache
/// Ưu tiên Redis -> fallback MemoryCache
public class CacheService : ICacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CacheService> _logger;
    private int _distributedCacheEnabled = 1;

    public CacheService(
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        ILogger<CacheService> logger)
    {
        _distributedCache = distributedCache;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    /// Lấy dữ liệu từ cache (ưu tiên Redis)
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            if (IsDistributedCacheEnabled())
            {
                try
                {
                    var redisData = await _distributedCache.GetStringAsync(key, cancellationToken);
                    if (!string.IsNullOrEmpty(redisData))
                    {
                        _logger.LogInformation("Cache hit (Redis) for key: {Key}", key);
                        return JsonSerializer.Deserialize<T>(redisData);
                    }
                }
                catch (Exception ex)
                {
                    DisableDistributedCache(ex, key, "getting");
                }
            }

            if (_memoryCache.TryGetValue(key, out T? memoryData))
            {
                _logger.LogInformation("Cache hit (Memory) for key: {Key}", key);
                return memoryData;
            }

            _logger.LogInformation("Cache miss for key: {Key}", key);
            return default;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache for key: {Key}", key);
            return default;
        }
    }

    /// Set dữ liệu vào cache (cả Redis + Memory)
    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
            };

            var jsonData = JsonSerializer.Serialize(value);

            if (IsDistributedCacheEnabled())
            {
                try
                {
                    await _distributedCache.SetStringAsync(key, jsonData, options, cancellationToken);
                }
                catch (Exception ex)
                {
                    DisableDistributedCache(ex, key, "setting");
                }
            }

            _memoryCache.Set(key, value, expiration ?? TimeSpan.FromMinutes(10));

            _logger.LogInformation("Cache set for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache for key: {Key}", key);
        }
    }

    /// Xóa cache (cả Redis + Memory)
    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            if (IsDistributedCacheEnabled())
            {
                try
                {
                    await _distributedCache.RemoveAsync(key, cancellationToken);
                }
                catch (Exception ex)
                {
                    DisableDistributedCache(ex, key, "removing");
                }
            }

            _memoryCache.Remove(key);

            _logger.LogInformation("Cache removed for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache for key: {Key}", key);
        }
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        var val = await GetAsync<object>(key, cancellationToken);
        return val != null;
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var cached = await GetAsync<T>(key, cancellationToken);
        if (cached != null) return cached;
        var value = await factory();
        await SetAsync(key, value, expiration, cancellationToken);
        return value;
    }

    /// Xóa nhiều key theo pattern 
    public Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("RemoveByPatternAsync not implemented. Pattern: {Pattern}", pattern);
        return Task.CompletedTask;
    }

    private bool IsDistributedCacheEnabled()
    {
        return Volatile.Read(ref _distributedCacheEnabled) == 1;
    }

    private void DisableDistributedCache(Exception ex, string key, string operation)
    {
        if (Interlocked.Exchange(ref _distributedCacheEnabled, 0) == 1)
        {
            _logger.LogWarning(ex,
                "Distributed cache unavailable while {Operation} key {Key}. Falling back to memory cache only.",
                operation,
                key);
            return;
        }

        _logger.LogDebug(ex,
            "Distributed cache still unavailable while {Operation} key {Key}. Using memory cache fallback.",
            operation,
            key);
    }
}
