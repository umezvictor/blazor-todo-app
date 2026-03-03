using Shared;

namespace MainWebApp.Auth;

public interface ITokenProvider
{
    Task<GenerateAccessTokenResponse> GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(string userId);
}
