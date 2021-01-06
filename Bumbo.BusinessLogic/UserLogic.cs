using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.IO;
using System.Security.Claims;

namespace Bumbo.BusinessLogic
{
	public class UserLogic
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly IWebHostEnvironment _webHostEnvironment;

		public UserLogic(UserManager<IdentityUser> userManager, IWebHostEnvironment iWebHostEnvironment)
		{
			_webHostEnvironment = iWebHostEnvironment;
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
					BranchId = ctx.Employees.GetByUserId(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id).BranchId,
					//Branch = ctx.Employees.GetByUserId(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id).Branch,
					IsSick = false
				};

				ctx.Employees.Add(employee);
				ctx.SaveChanges();
			}

			return true;
		}

		public bool UploadProfileImage(IFormFile file, IdentityUser user)
		{
			if (file.Length > 4 * 1024 * 1024)
			{
				return false;
			}

			string uploaddir = Path.Combine(_webHostEnvironment.WebRootPath, "images"),
			filename = user.Id + ".jpg";
			string filepath = Path.Combine(uploaddir, filename);

			using (FileStream fileStream = new FileStream(filepath, FileMode.Create))
			{
				try
				{
					file.CopyTo(fileStream);
				}
				catch (Exception)
				{
					return false;
				}
			}

			return true;
		}
	}
}
