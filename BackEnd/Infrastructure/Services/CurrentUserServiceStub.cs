namespace EduPay.Infrastructure.Services;

/// Reads current user from JWT claims in HttpContext.
public sealed class CurrentUserServiceStub : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserServiceStub(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var sub = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");
            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Email => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
                           ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("email");

    public string? Phone => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.MobilePhone)
                           ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("phone");

    public string? Role => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role)
                          ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("role");

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
