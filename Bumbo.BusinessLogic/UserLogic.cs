using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
	public class UserLogic
	{
		private UserManager<IdentityUser> _userManager;

		public UserLogic(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
		}

		public bool CreateEmployeeAndUser(Models.Employee newEmployeeData, ClaimsPrincipal currentUser)
		{
			IdentityUser user = new IdentityUser
			{
				UserName = newEmployeeData.Email,
				Email = newEmployeeData.Email,
				EmailConfirmed = true
			};

			IdentityResult result = _userManager.CreateAsync(user, newEmployeeData.Password).Result;

			if (!result.Succeeded)
			{
				return false;
			}

			if (newEmployeeData.Function.Equals(Constants.MANAGER_ROLE))
			{
				_userManager.AddToRoleAsync(user, Constants.MANAGER_ROLE).Wait();
			}
			else
			{
				_userManager.AddToRoleAsync(user, Constants.EMPLOYEE_ROLE).Wait();
			}

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				Employee employee = new Employee()
				{
					Id = Guid.NewGuid().ToString(),
					UserId = user.Id,
					FirstName = newEmployeeData.FirstName,
					Infix = newEmployeeData.Infix,
					LastName = newEmployeeData.LastName,
					Birthdate = newEmployeeData.Birthdate,
					PostalCode = newEmployeeData.PostalCode,
					HouseNumber = newEmployeeData.HouseNumber,
					PhoneNumber = newEmployeeData.PhoneNumber,
					Email = newEmployeeData.Email,
					EmploymentDate = newEmployeeData.EmploymentDate,
					Scale = newEmployeeData.Scale,
					Function = ctx.Functions.Find(newEmployeeData.Function),
					BranchId = ctx.Employees.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id).BranchId,
					//Branch = ctx.Employees.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id).Branch,
					IsSick = false
				};

				ctx.Employees.Add(employee);
				ctx.SaveChanges();
			}

			return true;
		}
	}
}
