using Microsoft.AspNetCore.Identity;
using Shared;

namespace MainWebApp.Services;

public class UserService(UserManager<User> userManager, ApplicationDbContext dbContext) : IUserService
{

    public async Task<Result<User>> FindUserByEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user != null)
            return user;

        return Result.Failure<User>(UserErrors.NotFoundByEmail);

    }

    public async Task<Result<User>> FindUserByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user != null)
            return user;

        return Result.Failure<User>(UserErrors.NotFoundById);

    }


    public async Task<Result<string>> CreateUser(UserDto request)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user != null)
                return Result.Failure<string>(UserErrors.EmailNotUnique);

            var newUser = new User
            {
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserName = request.Email,
                EmailConfirmed = true,  //added this line for testing purpose. remove for production systems
            };

            var result = await userManager.CreateAsync(newUser, request.Password);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                return Result.Failure<string>(UserErrors.UserRegistrationFailed);
            }

            await userManager.AddToRoleAsync(newUser, request.Role.ToString()!);
            await transaction.CommitAsync();

            return Result.Success<string>(newUser.Id);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw new ApplicationException($"An error occured when creating user with email {request.Email}");
        }
    }
}


public interface IUserService
{
    Task<Result<User>> FindUserByEmailAsync(string email);
    Task<Result<User>> FindUserByIdAsync(string id);
    Task<Result<string>> CreateUser(UserDto request);
}