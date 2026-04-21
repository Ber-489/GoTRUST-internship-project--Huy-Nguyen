namespace EduPay.Infrastructure.Security;

/// Generates JWT access tokens for the frontend to store and send in Authorization headers.
public sealed class JwtTokenService : IJwtService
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

    public string GenerateAccessToken(User user)
        => CreateAccessToken(user);

    public RefreshToken GenerateRefreshToken()
        => new()
        {
            Id = Guid.NewGuid(),
            Token = Guid.NewGuid().ToString("N"),
            CreatedAt = DateTime.UtcNow,
        };

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _settings.Issuer,
            ValidateAudience = true,
            ValidAudience = _settings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey)),
            ValidateLifetime = false,
            ClockSkew = TimeSpan.Zero,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, validationParameters, out var securityToken);
            if (securityToken is JwtSecurityToken jwtToken &&
                jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
            {
                return principal;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    public Guid? GetUserIdFromToken(string token)
    {
        var principal = GetPrincipalFromExpiredToken(token);
        var sub = principal?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                  ?? principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? principal?.FindFirstValue("sub");
        return Guid.TryParse(sub, out var userId) ? userId : null;
    }

    public string? GetEmailFromToken(string token)
    {
        var principal = GetPrincipalFromExpiredToken(token);
        return principal?.FindFirstValue(JwtRegisteredClaimNames.Email)
               ?? principal?.FindFirstValue(ClaimTypes.Email)
               ?? principal?.FindFirstValue("email");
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

