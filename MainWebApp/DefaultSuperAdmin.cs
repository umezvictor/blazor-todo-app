using Microsoft.AspNetCore.Identity;
using Shared;

namespace MainWebApp;

public static class DefaultRoles
{
    public static async Task SeedAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        //Seed Roles
        await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
        await roleManager.CreateAsync(new IdentityRole("Admin"));
        await roleManager.CreateAsync(new IdentityRole("User"));

    }
}


public static class DefaultSuperAdmin
{
    public static async Task SeedAsync(UserManager<User> userManager)
    {
        //Seed Default User
        var defaultUser = new User
        {
            UserName = "victorblaze@gmail.com",
            Email = "victorblaze@gmail.com",
            PhoneNumber = "081786666666",
            FirstName = "Victor",
            LastName = "Umezuruike",
            EmailConfirmed = true,
            PhoneNumberConfirmed = true,


        };
        if (userManager.Users.All(u => u.Id != defaultUser.Id))
        {
            var user = await userManager.FindByEmailAsync(defaultUser.Email);
            if (user == null)
            {
                await userManager.CreateAsync(defaultUser, "123Pa$$word!");
                await userManager.AddToRoleAsync(defaultUser, UserRoleType.SuperAdmin.ToString());
            }
        }

    }
}
