namespace Shared;
public static class UserErrors
{
    public static Error NotFound(string userId) => Error.NotFound(
        "Users.NotFound",
        $"The user with the Id = '{userId}' was not found");

    public static Error Unauthorized() => Error.Failure(
        "Users.Unauthorized",
        "You are not authorized to perform this action.");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "Users.NotFoundByEmail",
        "The user with the specified email was not found");

    public static readonly Error NotFoundById = Error.NotFound(
        "Users.NotFoundById",
        "The user with the specified id was not found");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "Users.EmailNotUnique",
        "The provided email already exists");

    public static readonly Error InvalidCredentials = Error.Failure(
        "Users.InvalidCredentials",
        "Invalid credentials");

    public static readonly Error EmailNotVerified = Error.Failure(
       "Users.EmailNotVerified",
       "Your email has not been verified.");

    public static readonly Error RefreshTokenExpired = Error.Failure(
       "Users.RefreshTokenExpired",
       "The refresh token has expired");

    public static readonly Error UserRegistrationFailed = Error.Failure(
      "Users.UserRegistrationFailed",
      "User registration failed");
}
