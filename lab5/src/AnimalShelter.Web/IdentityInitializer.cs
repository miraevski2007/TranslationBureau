using Microsoft.AspNetCore.Identity;
namespace AnimalShelter.Web
{
    // Этот класс создает роли и главного администратора при первом запуске
    public static class IdentityInitializer
    {
        public const string AdminRole = "Admin";
        public const string UserRole = "User";

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Создаю роль Admin, если её нет
            if (!await roleManager.RoleExistsAsync(AdminRole))
                await roleManager.CreateAsync(new IdentityRole(AdminRole));
            
            // Создаю роль User, если её нет
            if (!await roleManager.RoleExistsAsync(UserRole))
                await roleManager.CreateAsync(new IdentityRole(UserRole));

            // Создаю главного администратора
            var adminEmail = "admin@mail.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail };
                // Пароль 123456 (так как мы отключили строгие проверки в Program.cs)
                var result = await userManager.CreateAsync(admin, "123456");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, AdminRole);
            }
        }
    }
}
