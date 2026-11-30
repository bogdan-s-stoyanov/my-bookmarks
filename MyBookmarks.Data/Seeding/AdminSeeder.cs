using Microsoft.AspNetCore.Identity;
using MyBookmarks.Common.Constants;

namespace MyBookmarks.Data.Seeding
{
    public static class AdminSeeder
    {
        private const string AdminEmail = "admin@mybookmarks.test";
        private const string AdminPassword = "Admin123!";

        public static async Task SeedAsync(UserManager<IdentityUser> userManager)
        {
            IdentityUser? admin = await userManager.FindByEmailAsync(AdminEmail);

            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager
                    .CreateAsync(admin, AdminPassword);

                if (!createResult.Succeeded)
                {
                    string errors = string.Join(
                        "; ",
                        createResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Could not create the demo administrator: {errors}");
                }
            }

            if (await userManager.IsInRoleAsync(admin, RoleConstants.Administrator))
            {
                return;
            }

            IdentityResult roleResult = await userManager
                .AddToRoleAsync(admin, RoleConstants.Administrator);

            if (!roleResult.Succeeded)
            {
                string errors = string.Join(
                    "; ",
                    roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Could not assign the Administrator role: {errors}");
            }
        }
    }
}
