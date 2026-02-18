using Handler_and_Requirement_for_TaskStatus.Models;
using Microsoft.AspNetCore.Identity;

namespace Handler_and_Requirement_for_TaskStatus.Data;

public class RoleSeeder
{
    // Admin    -> Project: all endpoints
    // Manager  -> Project: all endpoints beyonds Delete
    // User     -> Project: Get all, Get by Id

    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var roles = new[] { "Admin", "Manager", "User" };

        foreach (var role in roles)
        {
            if(!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = "admin@taskflow.com";
        var adminPassword = "Admin123!";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Tuqitos",
                LastName = "Nasiblitos",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            var result = await userManager.CreateAsync(admin);

            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

    }
}
