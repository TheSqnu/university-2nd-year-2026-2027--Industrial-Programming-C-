using Lab07Html.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace Lab07Html.Services;

public static class DbInitializer
{
    public const string AdminRole = "admin";

    public static async Task SeedAsync(UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles)
    {
        if (!await roles.RoleExistsAsync(AdminRole))
        {
            EnsureSucceeded(await roles.CreateAsync(new IdentityRole(AdminRole)));
        }

        await GetOrCreateUserAsync(users, "user@грязнулька.ру", "user@mail.ru");
        var admin = await GetOrCreateUserAsync(users, "admin@грязнулька.ру", "admin@mail.ru");

        if (!await users.IsInRoleAsync(admin, AdminRole))
        {
            EnsureSucceeded(await users.AddToRoleAsync(admin, AdminRole));
        }
    }

    private static async Task<ApplicationUser> GetOrCreateUserAsync(
        UserManager<ApplicationUser> users, string email, string previousEmail)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = await users.FindByEmailAsync(previousEmail);
        if (user is not null)
        {
            user.Email = email;
            user.UserName = email;
            EnsureSucceeded(await users.UpdateAsync(user));
            return user;
        }

        user = new ApplicationUser { Email = email, UserName = email };
        EnsureSucceeded(await users.CreateAsync(user, "123456"));
        return user;
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }
}
