namespace EduPay.Domain.Entities;

/// User account used for authentication/authorization.
public sealed class User : BaseEntity
{
    /// Email used for login/OTP flows.
    public string Email { get; set; } = string.Empty;

    /// Optional phone number; login screen allows email or phone.
    public string? PhoneNumber { get; set; }

    /// Password hash (PBKDF2). Never store plaintext passwords.
    public string PasswordHash { get; set; } = string.Empty;

    /// Display name shown in the UI header/avatar menu.
    public string FullName { get; set; } = "EduPay User";

    /// User role as UserRole enum; JWT includes this role claim.
    public UserRole Role { get; set; } = UserRole.Admin;

    public AccountStatus Status { get; set; } = AccountStatus.Active;

    public bool IsVerified { get; set; } = false;

    public int FailedLoginAttempts { get; set; }

    public DateTime? LockedUntil { get; set; }

    // Legacy optional field kept for backward compatibility.
    public Guid? AccountId { get; set; }
}

