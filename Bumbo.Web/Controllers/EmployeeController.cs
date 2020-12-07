using System;
using System.Collections.Generic;
using System.Globalization;
using Bumbo.BusinessLogic;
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

        public IActionResult WorkedHoursIndex([FromQuery] string week)
        {
	        if (week == null)
	        {
		        Calendar cal = CultureInfo.CurrentCulture.Calendar;
		        week = cal.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday).ToString();
	        }
	        ShiftsWorkedViewModel viewModel = new ShiftsWorkedViewModel
	        {
		        ShiftsWorked = _employeeLogic.ShiftsWorkedByEmployee(User),
		        ShowShiftsOfWeek = week
	        };
	        viewModel.ShiftWeeks = _employeeLogic.GetWeeksWithShiftsWorked(viewModel.ShiftsWorked);
	        return View(viewModel);
        }

        public IActionResult WorkedHoursDetails(string day, string redirectToWeek, string employee, string startTime)
        {
	        ShiftWorked shiftWorked = _employeeLogic.GetShiftWorkedOnDayByEmployee(day, employee, startTime);

	        if (shiftWorked == null)
	        {
		        return WorkedHoursIndex(redirectToWeek);
	        }

	        TimeSpan diff = shiftWorked.End.TimeOfDay - shiftWorked.Begin.TimeOfDay;

	        ShiftWorkedDetailsViewModel shiftWorkedDetailsViewModel = new ShiftWorkedDetailsViewModel
	        {
		        ShiftWorked = shiftWorked, RedirectToWeek = redirectToWeek,
		        MinutesOfBreak = _employeeLogic.GetBreakMinutesByWorkedHours(diff.TotalMinutes)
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
	        EmployeeSchedule viewModel = new EmployeeSchedule()
	        {
		        ShiftsWorked = _employeeLogic.GetShiftsPlanned(User),
		        ShowShiftsOfWeek = week
	        };
	        viewModel.ShiftWeeks = _employeeLogic.GetWeeksWithShiftsPlanned(viewModel.ShiftsWorked);
	        return View(viewModel);
        }
	}
}
