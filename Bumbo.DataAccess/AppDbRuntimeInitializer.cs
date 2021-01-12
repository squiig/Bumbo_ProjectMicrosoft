using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.DataAccess
{
	public static class AppDbRuntimeInitializer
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
			// Managers
			for (int i = 0; i < SeedLib.managers.Length; i++)
			{
				Employee manager = SeedLib.managers[i];
				manager.BranchId = i + 1;
				string mail = manager.Email;

				if (userManager.FindByEmailAsync(mail).Result == null)
				{
					IdentityUser user = new IdentityUser
					{
						UserName = mail,
						Email = mail,
						EmailConfirmed = true
					};

					IdentityResult result = userManager.CreateAsync(user, SeedLib.DEFAULT_PASSWORD).Result;
					if (result.Succeeded)
					{
						userManager.AddToRoleAsync(user, manager.FunctionName).Wait();
					}

					using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
					{
						Branch branch = context.Branches.Find(manager.BranchId);
						Function function = context.Functions.Find(manager.FunctionName);
						if (branch == null || function == null)
							continue;

						manager.UserId = user.Id;

						context.Employees.Add(manager);
						context.SaveChanges();
					}
				}
			}

			// Employees setup
			List<Employee> employees = new List<Employee>();
			for (int i = 0; i < SeedLib.branches.Length; i++)
			{
				Branch branch = SeedLib.branches[i];
				foreach (Employee employeeTemplate in SeedLib.employees)
				{
					Employee employee = new Employee(employeeTemplate);
					employee.Id = Guid.NewGuid().ToString();
					employee.BranchId = branch.Id;
					employee.Email = employee.BranchId + employee.Email;
					employees.Add(employee);
				}
			}

			// Employees
			for (int i = 0; i < employees.Count; i++)
			{
				Employee employee = employees[i];
				string mail = employee.Email;

				if (userManager.FindByEmailAsync(mail).Result == null)
				{
					IdentityUser user = new IdentityUser
					{
						UserName = mail,
						Email = mail,
						EmailConfirmed = true
					};

					IdentityResult result = userManager.CreateAsync(user, SeedLib.DEFAULT_PASSWORD).Result;
					if (result.Succeeded)
					{
						userManager.AddToRoleAsync(user, employee.FunctionName).Wait();
					}

					using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
					{
						Branch branch = context.Branches.Find(employee.BranchId);
						Function function = context.Functions.Find(employee.FunctionName);
						if (branch == null || function == null)
							continue;

						employee.UserId = user.Id;

						context.Employees.Add(employee);
						context.SaveChanges();
					}

					SeedAvailabilities(employee.Id, 100);
					SeedSchoolSchedule(employee.Id, 100);
					GiveRandomDepartments(employee.Id);
					SeedShiftsPlanned(employee.Id, 14);
					SeedCheckInsAndShifts(employee.Id);

					var r = new Random();
					if (r.NextDouble() > .5f)
						SeedVacations(employee.Id, DateTime.Today.AddDays(14), DateTime.Today.AddDays(21));
				}
			}
		}

		private static void GiveRandomDepartments(string employeeId)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				var r = new Random();
				context.DepartmentEmployees.Add(new DepartmentEmployees()
				{
					EmployeeId = employeeId,
					DepartmentName = Departments.CASH_DESK
				});

				if (r.NextDouble() > .7f)
				{
					context.DepartmentEmployees.Add(new DepartmentEmployees()
					{
						EmployeeId = employeeId,
						DepartmentName = Departments.FRESH
					});
				}

				if (r.NextDouble() > .6f)
				{
					context.DepartmentEmployees.Add(new DepartmentEmployees()
					{
						EmployeeId = employeeId,
						DepartmentName = Departments.STOCKING
					});
				}

				context.SaveChanges();
			}
		}

		private static void SeedAvailabilities(string employeeId, int amountOfDays)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				for (int i = 0; i < amountOfDays; i++)
				{
					Availability a1 = new Availability() { EmployeeId = employeeId, Start = DateTime.Today.AddHours(7).AddDays(i), End = DateTime.Today.AddHours(10).AddDays(i) };
					Availability a2 = new Availability() { EmployeeId = employeeId, Start = DateTime.Today.AddHours(18).AddDays(i), End = DateTime.Today.AddHours(21).AddDays(i) };
					context.Availability.AddRange(a1, a2);
				}
				context.SaveChanges();
			}
		}

		private static void SeedShiftsPlanned(string employeeId, int amountOfDays)
		{
			var r = new Random();
			double halfOfDays = Math.Round(amountOfDays * .5);

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				string dep = context.DepartmentEmployees.Where(x => x.EmployeeId == employeeId).ToList().Last().DepartmentName;

				for (int i = 0; i < amountOfDays; i++)
				{
					var a1 = new ShiftPlanned()
					{
						EmployeeId = employeeId,
						Begin = DateTime.Today.AddHours(7).AddDays(-halfOfDays).AddDays(i),
						End = DateTime.Today.AddHours(10).AddDays(-halfOfDays).AddDays(i),
						DepartmentName = dep,
						IsPublished = true
					};
					var a2 = new ShiftPlanned()
					{
						EmployeeId = employeeId,
						Begin = DateTime.Today.AddHours(18).AddDays(-halfOfDays).AddDays(i),
						End = DateTime.Today.AddHours(21).AddDays(-halfOfDays).AddDays(i),
						DepartmentName = dep,
						IsPublished = true
					};

					if (r.NextDouble() > .5)
						context.ShiftsPlanned.Add(a1);

					if (r.NextDouble() > .5)
						context.ShiftsPlanned.Add(a2);
				}
				context.SaveChanges();
			}
		}

		private static void SeedSchoolSchedule(string employeeId, int amountOfDays)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				for (int i = 0; i < amountOfDays; i++)
				{
					SchoolSchedule s1 = new SchoolSchedule() { EmployeeId = employeeId, Start = DateTime.Today.AddHours(11).AddDays(i), End = DateTime.Today.AddHours(17).AddDays(i) };
					context.SchoolSchedules.Add(s1);
				}
				context.SaveChanges();
			}
		}

		private static void SeedVacations(string employeeId, DateTime start, DateTime end)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Vacation s1 = new Vacation() { EmployeeId = employeeId, Start = start, End = end };
				context.Vacations.Add(s1);
				context.SaveChanges();
			}
		}

		private static void SeedCheckInsAndShifts(string employeeId)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftPlanned> shifts = context.ShiftsPlanned.Where(x => x.EmployeeId == employeeId && x.Begin < DateTime.Today).ToList();
				foreach (ShiftPlanned shift in shifts)
				{
					var checkIn = new CheckIn() { EmployeeId = employeeId, In = shift.Begin, Out = shift.End };
					var shiftWorked = new ShiftWorked() { EmployeeId = employeeId, DepartmentName = shift.DepartmentName, Begin = shift.Begin, End = shift.End, IsApproved = true };
					context.CheckIns.Add(checkIn);
					context.ShiftsWorked.Add(shiftWorked);
				}
				context.SaveChanges();
			}
		}

		public static void Init(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            SeedRoles(roleManager);
            SeedUsers(userManager);
        }
    }
}
