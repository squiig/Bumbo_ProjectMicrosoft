using Bumbo.DataAccess;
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
		private readonly RoleManager<IdentityRole> _roleManager;

		public UserLogic(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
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
	}
}
