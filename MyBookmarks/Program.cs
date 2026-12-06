using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBookmarks.Common.Constants.Validation;
using MyBookmarks.Data;
using MyBookmarks.Data.Repositories;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Data.Seeding;
using MyBookmarks.Services;
using MyBookmarks.Services.Contracts;

namespace MyBookmarks
{
    /// <summary>
    /// Configures and starts the MVC application, Identity, data access and development demo seeding.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Starts the application and seeds demo data in Development.
        /// </summary>
        /// <remarks>
        /// Apply database migrations before startup.
        /// </remarks>
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<MyBookmarksDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = AccountValidationConstants.PasswordMinLength;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<MyBookmarksDbContext>();

            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IBookmarkRepository, BookmarkRepository>();
            builder.Services.AddScoped<IBookmarkService, BookmarkService>();
            builder.Services.AddScoped<ICollectionRepository, CollectionRepository>();
            builder.Services.AddScoped<ICollectionService, CollectionService>();
            builder.Services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();
            builder.Services.AddScoped<ISupportTicketService, SupportTicketService>();
            builder.Services.AddScoped<IFaqRepository, FaqRepository>();
            builder.Services.AddScoped<IFaqService, FaqService>();

            WebApplication app = builder.Build();

            using (IServiceScope scope = app.Services.CreateScope())
            {
                RoleManager<IdentityRole> roleManager = scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                await RoleSeeder.SeedAsync(roleManager);

                UserManager<IdentityUser> userManager = scope.ServiceProvider
                    .GetRequiredService<UserManager<IdentityUser>>();

                if (app.Environment.IsDevelopment())
                {
                    MyBookmarksDbContext dbContext = scope.ServiceProvider
                        .GetRequiredService<MyBookmarksDbContext>();

                    await DemoDataSeeder.SeedAsync(dbContext, userManager);
                    await AdminSeeder.SeedAsync(userManager);
                }

                await RoleSeeder.SeedUserRolesAsync(userManager);
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error/500");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets()
                .AllowAnonymous();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapRazorPages()
               .WithStaticAssets();

            app.MapFallbackToController("{**path}", "NotFoundPage", "Error")
                .AllowAnonymous();

            await app.RunAsync();
        }
    }
}
