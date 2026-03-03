using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Shared;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MainWebApp.Auth;

public class TokenProvider(UserManager<User> userManager) : ITokenProvider
{
    public async Task<GenerateAccessTokenResponse> GenerateAccessToken(User user)
    {
        var userClaims = await userManager.GetClaimsAsync(user);
        var roles = await userManager.GetRolesAsync(user);

        List<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                    new Claim(ClaimTypes.Email, user.Email!),
                    new Claim(ClaimTypes.Role, roles[0]),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),

                };
        //read harcoded values from config
        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsASecretKeyForJwtSigning12345!"));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
        int tokenLifeTime = 3600;
        DateTime expiresOnUtc = DateTime.UtcNow.AddSeconds(tokenLifeTime);
        var jwtSecurityToken = new JwtSecurityToken(
            issuer: "https://localhost:7024",
            audience: "https://localhost:7024",
            claims: claims,
            expires: expiresOnUtc,
            signingCredentials: signingCredentials);
        return new GenerateAccessTokenResponse { AccessToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken), ExpiresIn = tokenLifeTime };

    }


    public RefreshToken GenerateRefreshToken(string userId)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
            Expires = DateTime.UtcNow.AddDays(7),
            UserId = userId
        };

    }
}