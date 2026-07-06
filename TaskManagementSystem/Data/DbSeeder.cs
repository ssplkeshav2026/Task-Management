using Microsoft.AspNetCore.Identity;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Member" };

            foreach(var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            var adminEmail = "admin@gmail.com";
            var adminPassword = "Admin@123";

            var adminUser=await userManager.FindByEmailAsync(adminEmail);

            if(adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    FullName = "Admin User",
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                };

                await userManager.CreateAsync(adminUser,adminPassword); 
                await userManager.AddToRoleAsync(adminUser,"Admin"); 
            }

            var memberEmail = "member@gmail.com";
            var memberPassword = "Member@123";

            var memberUser = await userManager.FindByEmailAsync(memberEmail);

            if(memberUser == null)
            {
                memberUser = new ApplicationUser
                {
                    FullName = "Member User",
                    UserName = memberEmail,
                    Email = memberEmail,
                    EmailConfirmed = true,
                };

                await userManager.CreateAsync(memberUser,memberPassword);
                await userManager.AddToRoleAsync(memberUser, "Member");
            }
        }
    }
}