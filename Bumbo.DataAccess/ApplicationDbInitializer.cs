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
            if (roleManager.RoleExistsAsync(Roles.MANAGER).Result == false)
            {
                var role = new IdentityRole
                {
                    Name = Roles.MANAGER,
                    NormalizedName = Roles.MANAGER.ToUpper()
                };

                roleManager.CreateAsync(role).Wait();
            }

            if (roleManager.RoleExistsAsync(Roles.EMPLOYEE).Result == false)
            {
                IdentityRole role = new IdentityRole
                {
                    Name = Roles.EMPLOYEE,
                    NormalizedName = Roles.EMPLOYEE.ToUpper()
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
                    userManager.AddToRoleAsync(user, Roles.MANAGER).Wait();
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
