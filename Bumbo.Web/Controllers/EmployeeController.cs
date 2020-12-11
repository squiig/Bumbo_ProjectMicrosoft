using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Legal.GeneralLaborLaw;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class EmployeeController : Controller
	{
		private readonly UserLogic _userLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly FunctionLogic _functionLogic;
		private readonly UserManager<IdentityUser> _userManager;
		private CalendarLogic _calendarLogic;

		public EmployeeController(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_userLogic = new UserLogic(userManager);
			_employeeLogic = new EmployeeLogic(userManager);
			_functionLogic = new FunctionLogic();
			_calendarLogic = new CalendarLogic();
		}

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult Index()
		{
			List<Employee> employees = _employeeLogic.GetAllEmployees();
			return View(employees);
		}

		[Authorize(Roles = Constants.MANAGER_ROLE)]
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
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult CreateEmployee(EmployeeUserViewModel employeeUserViewModel)
		{
			if (ModelState.IsValid && employeeUserViewModel.Password == employeeUserViewModel.VerifyPassword)
			{
				if (_userManager.FindByEmailAsync(employeeUserViewModel.Email).Result != null)
				{
					ViewData["error"] = "Een account bestaat al met dit emailadres";
					return View(employeeUserViewModel);
				}

				_userLogic.CreateEmployeeAndUser(employeeUserViewModel, User);

				return RedirectToAction("Index");
			}

			List<Function> functions = _functionLogic.GetAllFunctions();
			foreach (Function function in functions)
			{
				SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
				employeeUserViewModel.Functions.Add(item);
			}

			return View(employeeUserViewModel);
		}

		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		public IActionResult WorkedHoursIndex([FromQuery] string week)
		{
			if (week == null)
			{
				Calendar cal = CultureInfo.CurrentCulture.Calendar;
				week = cal.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday).ToString();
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

		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		public IActionResult WorkedHoursDetails(string day, string redirectToWeek, string employee, string startTime)
		{
			ShiftWorked shiftWorked = _employeeLogic.GetShiftWorkedOnDayByEmployee(day, employee, startTime);

			if (shiftWorked == null)
			{
				return WorkedHoursIndex(redirectToWeek);
			}

			GLLContract gllContract = new GLLContract(_userManager);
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

		public IActionResult Schedule([FromQuery] string week)
		{
			if (week == null)
			{
				Calendar cal = CultureInfo.CurrentCulture.Calendar;
				week = cal.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday).ToString();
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

        [Authorize(Roles = Constants.MANAGER_ROLE)]
        public IActionResult Index()
        {
            List<Employee> employees = _employeeLogic.GetAllEmployees();
            return View(employees);
        }

        [Authorize(Roles = Constants.MANAGER_ROLE)]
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
        [Authorize(Roles = Constants.MANAGER_ROLE)]
        public IActionResult CreateEmployee(EmployeeUserViewModel employeeUserViewModel)
        {
            if (ModelState.IsValid && employeeUserViewModel.Password == employeeUserViewModel.VerifyPassword)
            {
                if (_userManager.FindByEmailAsync(employeeUserViewModel.Email).Result != null)
                {
                    ViewData["error"] = "Een account bestaat al met dit emailadres";
                    return View(employeeUserViewModel);
                }

                _userLogic.CreateEmployeeAndUser(employeeUserViewModel, User);

                return RedirectToAction("Index");
            }

            List<Function> functions = _functionLogic.GetAllFunctions();
            foreach (Function function in functions)
            {
                SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
                employeeUserViewModel.Functions.Add(item);
            }

            return View(employeeUserViewModel);
        }

        [Authorize(Roles = Constants.EMPLOYEE_ROLE)]
        public IActionResult WorkedHoursIndex([FromQuery] string week)
        {
	        if (week == null)
	        {
		        CalendarLogic calendarLogic = new CalendarLogic();
		        week = calendarLogic.GetIso8601WeekOfYear(DateTime.Now).ToString();
	        }

	        Dictionary<string, List<ShiftWorked>> shiftsWorked = _employeeLogic.GetShiftsWorkedPerWeekByEmployee(User);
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

        [Authorize(Roles = Constants.EMPLOYEE_ROLE)]
        public IActionResult WorkedHoursDetails(string day, string redirectToWeek, string employee, string startTime)
        {
	        ShiftWorked shiftWorked = _employeeLogic.GetShiftWorkedOnDayByEmployee(day, employee, startTime);

	        if (shiftWorked == null)
	        {
		        return WorkedHoursIndex(redirectToWeek);
	        }

	        GLLContract gllContract = new GLLContract(_userManager);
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
        
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult Edit(string id)
		{
			Employee employee = _employeeLogic.GetEmployee(id);
			if (employee == null)
			{
				return RedirectToAction("Index");
			}

			List<Function> functions = _functionLogic.GetAllFunctions();
			EmployeeViewModel model = new EmployeeViewModel(employee);
			foreach (Function function in functions)
			{
				SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
				model.Functions.Add(item);
			}

			return View(model);
		}

		[HttpPost, ActionName("Edit")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult EditEmployee(EmployeeViewModel employeeViewModel)
		{
			if (ModelState.IsValid)
			{
				Bumbo.BusinessLogic.Models.Employee employee = employeeViewModel;
				_employeeLogic.UpdateEmployee(employeeViewModel.Id, employee);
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

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult UpdateIsSick(string id)
		{
			if (ModelState.IsValid)
			{
				_employeeLogic.UpdateEmployeeIsSick(id);
			}

			return RedirectToAction("Index");
		}

		[ActionName("Vacation")]
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult RegisterVacation(string id)
		{
			RegisterVacationViewModel registerVacationViewModel = new RegisterVacationViewModel();
			var employee = _employeeLogic.GetEmployee(id);
			registerVacationViewModel.EmployeeId = employee.Id;
			registerVacationViewModel.EmployeeFullName = $"{employee.Infix} {employee.LastName}, {employee.FirstName}";
			registerVacationViewModel.Start = DateTime.Today;
			registerVacationViewModel.End = DateTime.Today;
			return View(registerVacationViewModel);
		}


		[HttpPost, ActionName("Vacation")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public IActionResult RegisterVacation(RegisterVacationViewModel registerVacationViewModel)
		{
			if (ModelState.IsValid)
			{
				_employeeLogic.RegisterVacation(registerVacationViewModel.ToVacation());
			}

			return RedirectToAction("Index");
		}
	}
}
