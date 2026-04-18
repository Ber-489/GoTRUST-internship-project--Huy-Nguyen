namespace EduPay.Application.Common.Interfaces;

/// Password hashing abstraction (PBKDF2 in Infrastructure).
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string storedHash);
}

