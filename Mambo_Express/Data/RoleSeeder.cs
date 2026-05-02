using Microsoft.AspNetCore.Identity;

namespace Mambo_Express.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Defina as roles que sua aplicação usa
            string[] roleNames = { "Admin", "Agente", "Cliente" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    // Cria a role se não existir
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }
    }
}