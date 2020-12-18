using System;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.DataAccess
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
                IdentityRole role = new IdentityRole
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
                IdentityUser user = new IdentityUser
                {
                    UserName = "manager@example.com",
                    Email = "manager@example.com",
                    EmailConfirmed = true
                };

                IdentityResult result = userManager.CreateAsync(user, "Test1234-").Result;

                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, Constants.MANAGER_ROLE).Wait();
                }

                using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
                {
                    Branch branch = context.Branches.Find(1);
                    Function function = context.Functions.Find("Manager");
					Employee employee = new Employee()
					{
						Id = Guid.NewGuid().ToString(),
						UserId = user.Id,
						FirstName = "Man",
						LastName = "Eger",
						Birthdate = DateTime.Today,
						PostalCode = "1234 AB",
						HouseNumber = "1",
						PhoneNumber = "0612345678",
						Email = "manager@example.com",
						EmploymentDate = DateTime.Today,
						Scale = 1,
						FunctionName = function.Name,
						BranchId = branch.Id,
						IsSick = false
					};
                    context.Employees.Add(employee);
                    context.SaveChanges();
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
