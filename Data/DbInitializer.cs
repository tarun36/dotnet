using Microsoft.AspNetCore.Identity;
using Group5ECommerceApp.Models;

namespace Group5ECommerceApp.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create admin user
            var adminUser = await userManager.FindByEmailAsync("admin@example.com");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@example.com",
                    Email = "admin@example.com",
                    FullName = "Administrator",
                    IsAdmin = true,
                    RegisterDate = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create regular user
            var regularUser = await userManager.FindByEmailAsync("user@example.com");
            if (regularUser == null)
            {
                regularUser = new ApplicationUser
                {
                    UserName = "user@example.com",
                    Email = "user@example.com",
                    FullName = "Regular User",
                    IsAdmin = false,
                    RegisterDate = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(regularUser, "User123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(regularUser, "User");
                }
            }

            // Fix menu links: remove /Account from start
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ECommerceContext>();
                var menus = context.Menus.ToList();
                bool changed = false;
                foreach (var menu in menus)
                {
                    if (!string.IsNullOrEmpty(menu.Link) && menu.Link.StartsWith("/Account/", StringComparison.OrdinalIgnoreCase))
                    {
                        menu.Link = menu.Link.Replace("/Account", "");
                        changed = true;
                    }
                }
                if (changed)
                {
                    context.SaveChanges();
                }
            }
        }
    }
}
