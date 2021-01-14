using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Bumbo.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bumbo.DataAccess;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Bumbo.DataAccess.Helpers;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class CheckInController : Controller
	{
		private CheckInLogic _checkInLogic;
		private readonly UserManager<IdentityUser> _userManager;

		public CheckInController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_userManager = userManager;
			_checkInLogic = new CheckInLogic(_userManager, roleManager);
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		public IActionResult Index()
		{
			CheckInViewModel checkInViewModel = new CheckInViewModel();
			DepartmentLogic departmentLogic = new DepartmentLogic();
			checkInViewModel.Departments = departmentLogic.GetDepartmentNames();
			KeyValuePair<DateTime, bool> lastCheckIn = _checkInLogic.GetLastCheckIn(User);
			if (lastCheckIn.Value)
			{
				checkInViewModel.CheckIn = lastCheckIn.Key;
				checkInViewModel.SetCheckInString();
			}
			return View(checkInViewModel);
		}

		[HttpPost]
		[Authorize(Roles = Roles.EMPLOYEE)]
		public IActionResult Index(CheckInViewModel checkInViewModel)
		{
			DateTime checkInValue = DateTime.Now;
			if(checkInViewModel.CheckOut == new DateTime() && checkInViewModel.CheckIn != new DateTime())
			{
				_checkInLogic.CheckOut(User, checkInValue, checkInViewModel.Department);
			}
			else
			{
				_checkInLogic.CheckIn(User, checkInValue);
			}
			return RedirectToAction(nameof(Index));
		}
	}
}
