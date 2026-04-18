namespace EduPay.Application.Features.Auth.Commands;

/// Login command for MediatR-based auth flow.
public sealed record LoginCommand(string Identifier, string Password, bool RememberMe) : IRequest<LoginResponseDto>;

/// Handler uses the same credential logic as MVP login:
/// - identifier can be email OR phone number
/// - password is verified by IPasswordHasher
public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwt;

    public LoginCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher, IJwtService jwt)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var identifier = request.Identifier.Trim().ToLower();

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == identifier, ct);

        if (user is null)
        {
            user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PhoneNumber == identifier, ct);
        }

        var isValid = user != null && _passwordHasher.Verify(request.Password, user.PasswordHash);

        if (!isValid)
        {
            throw new InvalidOperationException("Thông tin đăng nhập không đúng.");
        }

        if (user!.Status != AccountStatus.Active)
        {
            throw new InvalidOperationException("Tài khoản đã bị khóa.");
        }

        var accessToken = _jwt.GenerateAccessToken(user);
        var accessExpiresAt = DateTime.UtcNow.AddMinutes(15);
        var refreshToken = Guid.NewGuid().ToString("N");
        var dtoUser = new UserDto(user.Id, user.Email, user.PhoneNumber, user.FullName, user.Role.ToString(), true);

        return new LoginResponseDto(accessToken, refreshToken, accessExpiresAt, dtoUser);
    }
}

