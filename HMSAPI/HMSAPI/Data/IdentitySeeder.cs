using HMSAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace HMSAPI.Data
{
    public static class IdentitySeeder
    {
        // Creates the three roles, plus one Admin account from appsettings ("SeedAdmin" section).
        // Safe to run on every startup - it only creates what's missing.
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var config = services.GetRequiredService<IConfiguration>();

            foreach (var role in Roles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

            if (await userManager.FindByEmailAsync(email) != null) return;

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "System Admin",
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                var reasons = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not seed the admin user: {reasons}");
            }

            await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}

