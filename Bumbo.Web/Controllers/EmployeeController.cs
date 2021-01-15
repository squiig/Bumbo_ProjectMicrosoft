using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Security.Claims;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.BusinessLogic.Legal.GeneralLaborLaw;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;
using Roles = Bumbo.BusinessLogic.Helpers.Roles;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class EmployeeController : Controller
	{
		private readonly UserLogic _userLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly FunctionLogic _functionLogic;
		private readonly UserManager<IdentityUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly CalendarLogic _calendarLogic;

		public EmployeeController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IWebHostEnvironment webHostEnvironment)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_userLogic = new UserLogic(userManager, webHostEnvironment, roleManager);
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
			_functionLogic = new FunctionLogic();
			_calendarLogic = new CalendarLogic();
		}

		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult Index()
		{
			Employee manager = _employeeLogic.GetEmployeeByUser(User);
			List<Employee> employees = _employeeLogic.GetAllEmployees()
				.Where(employee =>
					employee.BranchId == manager.BranchId &&
					employee.FunctionName == Roles.EMPLOYEE)
				.ToList();
			return View(employees);
		}

		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult Create()
		{
			List<Function> functions = _functionLogic.GetAllFunctions();
			EmployeeUserViewModel model = new EmployeeUserViewModel();
			foreach (Function function in functions)
			{
				SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
				model.Functions.Add(item);
			}

			return View(model);
		}

		[HttpPost, ActionName("Create")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult CreateEmployee(EmployeeUserViewModel employeeUserViewModel)
		{
			if (ModelState.IsValid && employeeUserViewModel.Password == employeeUserViewModel.VerifyPassword)
			{
				if (_userManager.FindByEmailAsync(employeeUserViewModel.Email).Result != null)
				{
					ViewData["error"] = "Een account bestaat al met dit emailadres";
					return View(employeeUserViewModel);
				}

				int branchId = _employeeLogic.GetEmployeeByUser(User).BranchId;
				Employee employee = _employeeLogic.CreateEmployeeWithUserAccount(employeeUserViewModel, branchId, employeeUserViewModel.Cash, employeeUserViewModel.Fresh, employeeUserViewModel.Shelves);

				if (employee == null)
					return View("Error");

				// email confirmation
				IdentityUser user = _userManager.FindByNameAsync(employeeUserViewModel.Email).Result;
				string token = _userManager.GenerateEmailConfirmationTokenAsync(user).Result;
				string confirmationLink = Url.Action(nameof(ConfirmEmail), "Employee",
					new {userId = user.Id, token = token}, Request.Scheme);

				// send email
				var emailHelper = new EmailHelper();
				emailHelper.SendEmail(employeeUserViewModel.Email, "Bevestig uw Bumbo account", confirmationLink);

				return RedirectToAction(nameof(Index));
			}

			List<Function> functions = _functionLogic.GetAllFunctions();
			foreach (Function function in functions)
			{
				SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
				employeeUserViewModel.Functions.Add(item);
			}

			return View(employeeUserViewModel);
		}

		[HttpGet]
		[AllowAnonymous]
		public IActionResult ConfirmEmail(string userId, string token)
		{
			if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
			{
				return NotFound();
			}

			IdentityUser user = _userManager.FindByIdAsync(userId).Result;
			if (user == null)
			{
				return View("Error", new ErrorViewModel()
				{
					Subject = "User not found",
					Message = $"Invalid user id: \"{userId}\""
				});
			}

			var result = _userManager.ConfirmEmailAsync(user, token).Result;

			if (result.Succeeded)
			{
				return View(new EmailConfirmedViewModel()
				{
					Email = user.Email
				});
			}

			return View("Error");
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		public IActionResult WorkedHoursIndex([FromQuery] string week)
		{
			if (week == null)
			{
				week = _calendarLogic.GetIso8601WeekOfYear(DateTime.Now).ToString();
			}

			Dictionary<string, List<ShiftWorked>> shiftsWorked = _employeeLogic.GetShifts<ShiftWorked>(User);
			ShiftsWorkedViewModel viewModel = new ShiftsWorkedViewModel
			{
				ShowShiftsOfWeek = week
			};

			if (shiftsWorked.Count == 0)
			{
				viewModel.ShiftsWorked = null;
			}
			else
			{
				viewModel.ShiftsWorked = shiftsWorked;
				viewModel.ShiftWeeks = _employeeLogic.GetWeeksWithShiftsWorked(viewModel.ShiftsWorked);
			}

			return View(viewModel);
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		public IActionResult WorkedHoursDetails(string day, string redirectToWeek, string employee, string startTime)
		{
			ShiftWorked shiftWorked = _employeeLogic.GetShiftWorkedOnDayByEmployee(day, employee, startTime);

			if (shiftWorked == null)
			{
				return WorkedHoursIndex(redirectToWeek);
			}

			GLLContract gllContract = new GLLContract(_userManager, _roleManager);
			decimal percentage = gllContract.GetNormalizedShiftPayoutPercentage(shiftWorked);

			TimeSpan diff = shiftWorked.End.TimeOfDay - shiftWorked.Begin.TimeOfDay;

			ShiftWorkedDetailsViewModel shiftWorkedDetailsViewModel = new ShiftWorkedDetailsViewModel
			{
				ShiftWorked = shiftWorked, RedirectToWeek = redirectToWeek,
				MinutesOfBreak = _employeeLogic.GetBreakMinutesByWorkedHours(diff.TotalMinutes),
				SurchargePercentage = (percentage - 1) * 100
			};

			return View(shiftWorkedDetailsViewModel);
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		public IActionResult Schedule([FromQuery] string week)
		{
			if (week == null)
			{
				week = _calendarLogic.GetIso8601WeekOfYear(DateTime.Now).ToString();
			}

			Dictionary<string, List<ShiftPlanned>> shiftsPlanned = _employeeLogic.GetShifts<ShiftPlanned>(User);

			foreach (string key in shiftsPlanned.Keys.ToList())
			{
				shiftsPlanned[key] = shiftsPlanned[key].Where(s => s.IsPublished).ToList();
			}

			EmployeeSchedule viewModel = new EmployeeSchedule()
			{
				ShowShiftsOfWeek = week
			};


			if (shiftsPlanned.Count == 0)
			{
				viewModel.ShiftsPlanned = null;
			}
			else
			{
				viewModel.ShiftsPlanned = shiftsPlanned;
				viewModel.ShiftWeeks = _employeeLogic.GetWeeksWithShiftsPlanned(viewModel.ShiftsPlanned);

			}

			return View(viewModel);
		}

		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult Edit(string id)
		{
			Employee employee = _employeeLogic.GetEmployee(id);
			if (employee == null)
			{
				return RedirectToAction("Index");
			}

			List<Function> functions = _functionLogic.GetAllFunctions();
			EmployeeViewModel model = new EmployeeViewModel(employee);
			model.SetDepartments(employee.Departments);
			foreach (Function function in functions)
			{
				SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
				model.Functions.Add(item);
			}

			return View(model);
		}

		[HttpPost, ActionName("Edit")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult EditEmployee(EmployeeViewModel employeeViewModel)
		{
			if (ModelState.IsValid)
			{
				Bumbo.BusinessLogic.Models.Employee employee = employeeViewModel;
				_employeeLogic.UpdateEmployee(employeeViewModel.Id, employee, employeeViewModel.Cash, employeeViewModel.Shelves, employeeViewModel.Fresh);
				return RedirectToAction("Index");
			}

			List<Function> functions = _functionLogic.GetAllFunctions();
			foreach (Function function in functions)
			{
				SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
				employeeViewModel.Functions.Add(item);
			}

			return View(employeeViewModel);
		}

		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult UpdateIsSick(string id)
		{
			if (ModelState.IsValid)
			{
				_employeeLogic.UpdateEmployeeIsSick(id);
			}

			return RedirectToAction("Index");
		}

		[ActionName("Delete")]
		[Authorize(Roles = Roles.MANAGER)]
		public async Task<IActionResult> Delete(EmployeeViewModel employeeViewModel)
		{
			if (ModelState.IsValid)
			{
				IdentityUser user = await _userManager.FindByIdAsync(employeeViewModel.UserId);
				await _userManager.DeleteAsync(user);
				_employeeLogic.DeleteEmployeeByUserId(employeeViewModel.UserId);
			}

			return RedirectToAction("Index");
		}

		[ActionName("Vacation")]
		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult RegisterVacation(string id)
		{
			RegisterVacationViewModel registerVacationViewModel = new RegisterVacationViewModel();
			Employee employee = _employeeLogic.GetEmployee(id);
			registerVacationViewModel.EmployeeId = employee.Id;
			registerVacationViewModel.EmployeeFullName = $"{employee.Infix} {employee.LastName}, {employee.FirstName}";
			registerVacationViewModel.Start = DateTime.Today;
			registerVacationViewModel.End = DateTime.Today;
			registerVacationViewModel.Vacations = new Dictionary<DateTime, DateTime>();

			foreach (Vacation vacation in employee.Vacations)
			{
				registerVacationViewModel.Vacations.Add(vacation.Start, vacation.End);
			}

			return View(registerVacationViewModel);
		}


		[HttpPost, ActionName("Vacation")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = Roles.MANAGER)]
		public IActionResult RegisterVacation(RegisterVacationViewModel registerVacationViewModel)
		{
			if (ModelState.IsValid)
			{
				_employeeLogic.RegisterVacation(registerVacationViewModel.ToVacation());
			}

			registerVacationViewModel.Vacations = new Dictionary<DateTime, DateTime>();

			Employee employee = _employeeLogic.GetEmployee(registerVacationViewModel.EmployeeId);
			foreach (Vacation vacation in employee.Vacations)
			{
				registerVacationViewModel.Vacations.Add(vacation.Start, vacation.End);
			}

			return View(registerVacationViewModel);
		}
	}
}
