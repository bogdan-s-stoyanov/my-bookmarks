using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyBookmarks.Common.Constants;

namespace MyBookmarks.Data.Seeding
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames =
            {
                RoleConstants.User,
                RoleConstants.Administrator
            };

            foreach (string roleName in roleNames)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                IdentityResult result = await roleManager.CreateAsync(
                    new IdentityRole(roleName));

                if (!result.Succeeded)
                {
                    string errors = string.Join(
                        "; ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Could not create role '{roleName}': {errors}");
                }
            }
        }

        public static async Task SeedUserRolesAsync(UserManager<IdentityUser> userManager)
        {
            List<IdentityUser> users = await userManager.Users
                .ToListAsync();

            foreach (IdentityUser user in users)
            {
                if (await userManager.IsInRoleAsync(user, RoleConstants.User))
                {
                    continue;
                }

                IdentityResult result = await userManager
                    .AddToRoleAsync(user, RoleConstants.User);

                if (!result.Succeeded)
                {
                    string errors = string.Join(
                        "; ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Could not assign the User role to user '{user.Id}': {errors}");
                }
            }
        }
    }
}
