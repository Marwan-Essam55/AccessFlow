using AccessFlow;

namespace AccessFlowAPI.Services.Interfaces
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateToken(User user, IList<string> roles);
    }
}