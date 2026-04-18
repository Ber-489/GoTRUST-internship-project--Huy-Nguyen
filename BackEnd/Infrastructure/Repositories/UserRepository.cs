namespace EduPay.Infrastructure.Repositories;

/// <summary>
/// User repository implementation backed by AppDbContext.
/// Keeps auth abstractions aligned to User-only domain model.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly IAppDbContext _db;

    public UserRepository(IAppDbContext db) => _db = db;

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> GetByPhoneAsync(string phoneNumber, CancellationToken cancellationToken = default)
        => await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);

    public async Task<bool> ExistsAsync(string emailOrPhone, CancellationToken cancellationToken = default)
        => await _db.Users.AnyAsync(
            u => u.Email == emailOrPhone || u.PhoneNumber == emailOrPhone,
            cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        => await _db.Users.AddAsync(user, cancellationToken);

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _db.Users.Update(user);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        _db.Users.Remove(user);
        return Task.CompletedTask;
    }
}
