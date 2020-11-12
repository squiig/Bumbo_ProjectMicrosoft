using Bumbo.Web.Data.Models;
using Bumbo.Web.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.Web.Data
{
    public static class ApplicationDbInitializer
    {
        public static void SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if (roleManager.RoleExistsAsync(Constants.MANAGER_ROLE).Result == false)
            {
                var role = new IdentityRole
                {
                    Name = Constants.MANAGER_ROLE,
                    NormalizedName = Constants.MANAGER_ROLE.ToUpper()
                };
                
                roleManager.CreateAsync(role).Wait();
            }

            if (roleManager.RoleExistsAsync(Constants.EMPLOYEE_ROLE).Result == false)
            {
                var role = new IdentityRole
                {
                    Name = Constants.EMPLOYEE_ROLE,
                    NormalizedName = Constants.EMPLOYEE_ROLE.ToUpper()
                };
                
                roleManager.CreateAsync(role).Wait();
            }
        }
        
        public static void SeedUsers(UserManager<IdentityUser> userManager)
        {
            if (userManager.FindByEmailAsync("manager@example.com").Result==null)
            {
                var user = new IdentityUser
                {
                    UserName = "TestManager",
                    Email = "manager@example.com",
                    EmailConfirmed = true
                };

                var result = userManager.CreateAsync(user, "Test1234-").Result;

                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, Constants.MANAGER_ROLE).Wait();
                }
            }
        }

        public static void SeedRolesAndUsers(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            SeedRoles(roleManager);
            SeedUsers(userManager);
        }
    }
}