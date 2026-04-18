namespace EduPay.Infrastructure.Adapters;

/// Adapter for password hashing implementation.
public sealed class PasswordHasherAdapter : IPasswordHasher
{
    private readonly PasswordHasher _inner;

    public PasswordHasherAdapter(PasswordHasher inner)
    {
        _inner = inner;
    }

    public string Hash(string password) => _inner.Hash(password);
    public bool Verify(string password, string storedHash) => _inner.Verify(password, storedHash);
}

