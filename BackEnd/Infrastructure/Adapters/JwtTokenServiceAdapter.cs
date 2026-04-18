namespace EduPay.Infrastructure.Adapters;

/// Adapter to expose Infrastructure JWT implementation to Application layer.
public sealed class JwtTokenServiceAdapter : IJwtService
{
    private readonly JwtTokenService _inner;

    public JwtTokenServiceAdapter(JwtTokenService inner)
    {
        _inner = inner;
    }

        public string GenerateAccessToken(User user)
        => _inner.CreateAccessToken(user);

        public RefreshToken GenerateRefreshToken()
        {
            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = Guid.NewGuid().ToString("N"),
                CreatedAt = DateTime.UtcNow
            };
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            return null; // TODO: implement later
        }

        public Guid? GetUserIdFromToken(string token)
        {
            return null; // TODO: implement later
        }

        public string? GetEmailFromToken(string token)
        {
            return null; // TODO: implement later
        }
}

