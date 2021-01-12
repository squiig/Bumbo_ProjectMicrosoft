using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.IO;

namespace Bumbo.BusinessLogic
{
	public class UserLogic
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly IWebHostEnvironment _webHostEnvironment;
		private readonly RoleManager<IdentityRole> _roleManager;

		public UserLogic(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_userManager = userManager;
			_roleManager = roleManager;
		}

		public UserLogic(UserManager<IdentityUser> userManager, IWebHostEnvironment iWebHostEnvironment, RoleManager<IdentityRole> roleManager)
		{
			_webHostEnvironment = iWebHostEnvironment;
			_userManager = userManager;
			_roleManager = roleManager;
		}

		public IdentityUser CreateUser(string email, string password)
		{
			IdentityUser user = new IdentityUser
			{
				UserName = email,
				Email = email
			};

			IdentityResult result = _userManager.CreateAsync(user, password).Result;

			if (!result.Succeeded)
			{
				return null;
			}

			return user;
		}

		public void AddUserToRole(IdentityUser user, string role)
		{
			if (_roleManager.RoleExistsAsync(role).Result == false)
			{
				return;
			}

			_userManager.AddToRoleAsync(user, role).Wait();
		}

		public bool UploadProfileImage(IFormFile file, IdentityUser user)
		{
			if (file == null)
				return false;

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
