using MainWebApp.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Shared;

namespace MainWebApp.Services;

public class AuthService(UserManager<User> userManager, SignInManager<User> signInManager,
           ApplicationDbContext todoContext, ITokenProvider tokenProvider, IMemoryCache memoryCache) : IAuthService
{

    public async Task<Result<AuthenticationResponse>> Login(AuthenticationRequest request)
    {

        AuthenticationResponse response = new AuthenticationResponse();
        string cacheKey = $"user_email_{request.Email}";

        var user = await memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60); // Cache for 10 minutes
            var userFromDb = await userManager.FindByEmailAsync(request.Email);
            return userFromDb;
        });

        if (user is null)
            return Result.Failure<AuthenticationResponse>(UserErrors.NotFoundByEmail);


        var result = await signInManager.PasswordSignInAsync(user.Email!, request.Password, false, lockoutOnFailure: false);
        if (!result.Succeeded)
            return Result.Failure<AuthenticationResponse>(UserErrors.InvalidCredentials);

        if (!user.EmailConfirmed)
            return Result.Failure<AuthenticationResponse>(UserErrors.EmailNotVerified);

        //create access token
        GenerateAccessTokenResponse accessTokenResponse = await tokenProvider.GenerateAccessToken(user);
        response.AccessToken = accessTokenResponse.AccessToken;
        response.Email = user.Email!;
        response.UserName = user.UserName!;
        response.UserId = user.Id;
        response.ExpiresIn = accessTokenResponse.ExpiresIn;

        //create refresh token
        var refreshToken = tokenProvider.GenerateRefreshToken(user.Id);
        todoContext.RefreshTokens.Add(refreshToken);
        await todoContext.SaveChangesAsync();

        response.RefreshToken = refreshToken.Token;

        return response;
    }


    public async Task<Result<AuthenticationResponse>> LoginWithGoogle(GoogleAuthenticationRequest request)
    {

        AuthenticationResponse response = new AuthenticationResponse();

        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
            return Result.Failure<AuthenticationResponse>(UserErrors.NotFoundByEmail);

        if (!user.EmailConfirmed)
            return Result.Failure<AuthenticationResponse>(UserErrors.EmailNotVerified);

        //create access token
        GenerateAccessTokenResponse accessTokenResponse = await tokenProvider.GenerateAccessToken(user);
        response.AccessToken = accessTokenResponse.AccessToken;
        response.Email = user.Email!;
        response.UserName = user.UserName!;
        response.UserId = user.Id;
        response.ExpiresIn = accessTokenResponse.ExpiresIn;

        //create refresh token
        var refreshToken = tokenProvider.GenerateRefreshToken(user.Id);
        todoContext.RefreshTokens.Add(refreshToken);
        await todoContext.SaveChangesAsync();

        response.RefreshToken = refreshToken.Token;

        return response;
    }


    public async Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenDto request)
    {
        RefreshTokenResponse response = new RefreshTokenResponse();
        //query the user/referesh token using the refreshToken from client
        RefreshToken? refreshToken = await todoContext.RefreshTokens
            .Include(u => u.User)
            .FirstOrDefaultAsync(u => u.Token == request.RefreshToken);

        if (refreshToken is null || refreshToken.Expires < DateTime.UtcNow)
        {
            return Result.Failure<RefreshTokenResponse>(UserErrors.RefreshTokenExpired);
        }

        //create a new access token
        var accessTokenResponse = await tokenProvider.GenerateAccessToken(refreshToken.User!);
        //new refresh token
        var newRefreshToken = tokenProvider.GenerateRefreshToken(refreshToken.User!.Id);
        //update referesh token
        refreshToken.Token = newRefreshToken.Token;
        refreshToken.Expires = DateTime.UtcNow.AddDays(7);

        await todoContext.SaveChangesAsync();

        //return new access token and new referesh tokem
        response.RefreshToken = newRefreshToken.Token;
        response.AccessToken = accessTokenResponse.AccessToken;
        response.ExpiresIn = accessTokenResponse.ExpiresIn;

        return response;
    }

}

public interface IAuthService
{
    Task<Result<AuthenticationResponse>> Login(AuthenticationRequest request);
    Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenDto request);
    Task<Result<AuthenticationResponse>> LoginWithGoogle(GoogleAuthenticationRequest request);
}