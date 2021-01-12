using System;
using System.Linq;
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

			#region employeeSeeding
			int repeatSeeding = 5;
			if (userManager.FindByEmailAsync("younger@example.com").Result == null)
			{
				IdentityUser user = new IdentityUser
				{
					UserName = "younger@example.com",
					Email = "younger@example.com",
					EmailConfirmed = true
				};

				IdentityResult result = userManager.CreateAsync(user, "Younger1234-").Result;

				if (result.Succeeded)
				{
					userManager.AddToRoleAsync(user, Roles.EMPLOYEE).Wait();
				}

				using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
				{
					Branch branch = context.Branches.Find(1);
					Function function = context.Functions.Find("Employee");
					Employee employee = new Employee() { Id = Guid.NewGuid().ToString(), UserId = user.Id, FirstName = "Younger", LastName = "Minor", Birthdate = DateTime.Today.AddYears(-14), PostalCode = "1234 CD", HouseNumber = "2", PhoneNumber = "0623456789", Email = "younger@example.com", EmploymentDate = DateTime.Today, Scale = 1, FunctionName = function.Name, BranchId = branch.Id, IsSick = false };
					foreach (Department department in context.Departments.ToList())
					{
						context.DepartmentEmployees.Add(new DepartmentEmployees() { DepartmentName = department.Name, EmployeeId = employee.Id });
					}
					context.Employees.Add(employee);
					context.SaveChanges();
					SeedAvailabilities(employee.Id, repeatSeeding);
					SeedSchoolSchedule(employee.Id, repeatSeeding);
				}
			}

			if (userManager.FindByEmailAsync("older@example.com").Result == null)
			{
				IdentityUser user = new IdentityUser
				{
					UserName = "older@example.com",
					Email = "older@example.com",
					EmailConfirmed = true
				};

				IdentityResult result = userManager.CreateAsync(user, "Older1234-").Result;

				if (result.Succeeded)
				{
					userManager.AddToRoleAsync(user, Roles.EMPLOYEE).Wait();
				}

				using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
				{
					Branch branch = context.Branches.Find(1);
					Function function = context.Functions.Find("Employee");
					Employee employee = new Employee() { Id = Guid.NewGuid().ToString(), UserId = user.Id, FirstName = "Older", LastName = "Minor", Birthdate = DateTime.Today.AddYears(-16), PostalCode = "5678 AB", HouseNumber = "3", PhoneNumber = "0634567890", Email = "older@example.com", EmploymentDate = DateTime.Today, Scale = 1, FunctionName = function.Name, BranchId = branch.Id, IsSick = false };
					foreach (Department department in context.Departments.ToList())
					{
						context.DepartmentEmployees.Add(new DepartmentEmployees() { DepartmentName = department.Name, EmployeeId = employee.Id });
					}
					context.Employees.Add(employee);
					context.SaveChanges();
					SeedAvailabilities(employee.Id, repeatSeeding);
					SeedSchoolSchedule(employee.Id, repeatSeeding);
				}
			}

			if (userManager.FindByEmailAsync("employee@example.com").Result == null)
			{
				IdentityUser user = new IdentityUser
				{
					UserName = "employee@example.com",
					Email = "employee@example.com",
					EmailConfirmed = true
				};

				IdentityResult result = userManager.CreateAsync(user, "Test5678-").Result;

				if (result.Succeeded)
				{
					userManager.AddToRoleAsync(user, Roles.EMPLOYEE).Wait();
				}

				using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
				{
					Branch branch = context.Branches.Find(1);
					Function function = context.Functions.Find("Employee");
					Employee employee = new Employee() { Id = Guid.NewGuid().ToString(), UserId = user.Id, FirstName = "Emp", LastName = "Loyee", Birthdate = DateTime.Today.AddYears(-18), PostalCode = "5678 CD", HouseNumber = "4", PhoneNumber = "0645678901", Email = "employee@example.com", EmploymentDate = DateTime.Today, Scale = 1, FunctionName = function.Name, BranchId = branch.Id, IsSick = false };
					foreach (Department department in context.Departments.ToList())
					{
						context.DepartmentEmployees.Add(new DepartmentEmployees() { DepartmentName = department.Name, EmployeeId = employee.Id });
					}
					context.Employees.Add(employee);
					context.SaveChanges();
					SeedAvailabilities(employee.Id, repeatSeeding);
				}
			}
			#endregion
        }

		private static void SeedAvailabilities(string employeeId, int repeatSeeding)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				for (int i = 0; i < repeatSeeding; i++)
				{
					Availability a1 = new Availability() { EmployeeId = employeeId, Start = DateTime.Today.AddHours(7).AddDays(i), End = DateTime.Today.AddHours(10).AddDays(i) };
					Availability a2 = new Availability() { EmployeeId = employeeId, Start = DateTime.Today.AddHours(18).AddDays(i), End = DateTime.Today.AddHours(21).AddDays(i) };
					context.Availability.AddRange(a1, a2);
				}
				context.SaveChanges();
			}
		}

		private static void SeedSchoolSchedule(string employeeId, int repeatSeeding)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				for (int i = 0; i < repeatSeeding; i++)
				{
					SchoolSchedule s1 = new SchoolSchedule() { EmployeeId = employeeId, Start = DateTime.Today.AddHours(11).AddDays(i), End = DateTime.Today.AddHours(17).AddDays(i) };
					context.SchoolSchedules.Add(s1);
				}
				context.SaveChanges();
			}
		}

        public static void SeedRolesAndUsers(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            SeedRoles(roleManager);
            SeedUsers(userManager);
        }
    }
}
