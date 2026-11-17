using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace AnimalShelter.Auth
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            string adminEmail = "admin@mail.com";
            string adminPassword = "12345";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var createAdmin = await userManager.CreateAsync(adminUser, adminPassword);
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            string userEmail = "user@mail.com";
            string userPassword = "12345";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var normalUser = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = true };
                var createUser = await userManager.CreateAsync(normalUser, userPassword);
                if (createUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(normalUser, "User");
                }
            }
        }
    }
}
