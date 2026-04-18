namespace EduPay.Infrastructure.Security;

/// Generates JWT access tokens for the frontend to store and send in Authorization headers.
public sealed class JwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public string CreateAccessToken(User user)
    {
        // Claims used by UI (name) and authorization checks (role).
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

/// JWT settings loaded from appsettings.json.
public sealed class JwtSettings
{
    public string Issuer { get; set; } = "EduPay";
    public string Audience { get; set; } = "EduPay.Frontend";

    // IMPORTANT: in production this must be a long random secret stored in a secret manager.
    public string SigningKey { get; set; } = "THIS_IS_DEMO_ONLY_CHANGE_ME_TO_A_LONG_RANDOM_SECRET";

    public int AccessTokenMinutes { get; set; } = 120;
}

