using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.Helpers;
using Bumbo.Web.ViewModels;
using Bumbo.Web.ViewModels.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;
using Roles = Bumbo.BusinessLogic.Helpers.Roles;

namespace Bumbo.Web.Controllers
{
	public class ScheduleController : Controller
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly ShiftPlannedLogic _shiftPlannedLogic;
		private readonly AvailabilityLogic _availabilityLogic;
		private readonly CalendarLogic _calendarLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly UserLogic _userLogic;

		public ScheduleController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_userManager = userManager;
			_shiftPlannedLogic = new ShiftPlannedLogic();
			_availabilityLogic = new AvailabilityLogic(userManager, roleManager);
			_calendarLogic = new CalendarLogic();
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
			_userLogic = new UserLogic(_userManager, roleManager);
		}

		[Authorize(Roles = Roles.MANAGER)]
		[Route("/rooster")]
		public IActionResult Index()
		{
			IdentityUser managerIdentity = _userManager.FindByNameAsync(User.Identity.Name).Result;
			Employee manager = _employeeLogic.GetEmployeeByUserId(managerIdentity.Id);
			List<ShiftPlanned> shiftsSinceThisWeek = _shiftPlannedLogic.GetShiftsPlannedSinceThisWeek(manager.BranchId);
			var scheduleViewModel = new ScheduleViewModel();
			scheduleViewModel.AddWeeks(_shiftPlannedLogic.GetWeeksAndYear(shiftsSinceThisWeek));
			return View(scheduleViewModel);
		}

		[Authorize(Roles = Roles.MANAGER)]
		[Route("/rooster/{weekNum}/{year}/{dayNum}")]
		[Route("/rooster/{weekNum}/{year}/{dayNum}/{filter}")]
		public IActionResult Details(int weekNum, int year, int dayNum, string filter)
		{
			if (dayNum == 7 || dayNum > 7)
			{
				dayNum = 0;
			}
			else if (dayNum < 0)
			{
				dayNum = 6;
			}

			DateTime currentDay = _calendarLogic.GetFirstDayOfWeek(weekNum, year);
			currentDay = currentDay.AddDays(dayNum);
			List<ShiftPlanned> shiftsForToday = _shiftPlannedLogic.GetShiftsForDay(currentDay);
			int branchId = _employeeLogic.GetEmployeeByUser(User).BranchId;
			List<Availability> availabilities = _availabilityLogic.FilterAvailabilities(_availabilityLogic.GetAvailabilitiesForSchedule(shiftsForToday, currentDay, branchId), filter);
			Dictionary<string, double> employeePlannedPerWeek = _availabilityLogic.CalculateEmployeePlannedPerWeek(availabilities, weekNum);


			ScheduleDetailsViewModel scheduleDetailsViewModel = new ScheduleDetailsViewModel
			{
				Day = currentDay,
				PlannedShifts = shiftsForToday,
				Availabilities = availabilities,
				CurrentDay = dayNum,
				Week = weekNum,
				Year = year,
				NextDay = dayNum + 1,
				PrevDay = dayNum - 1,
				Employees = null,
				PlannedTimePerEmployee = employeePlannedPerWeek,
				Filter = filter
			};

			return View(scheduleDetailsViewModel);
		}

		[HttpPost]
		[Authorize(Roles = Roles.MANAGER)]
		[Route("/rooster/create")]
		public IActionResult Create()
		{
			IdentityUser user = _userManager.GetUserAsync(User).Result;
			string employeeId = _employeeLogic.GetEmployeeByUserId(user.Id).Id;
			if (!_shiftPlannedLogic.CreateShiftForNewWeek(employeeId))
			{
				TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
			}

			return Redirect("/rooster");
		}

		[Route("/rooster/publish/{weekNummer}/{year}")]
		public IActionResult Publish(int weekNummer, int year)
		{
			DateTime day = _calendarLogic.GetFirstDayOfWeek(weekNummer, year);
			if (!_shiftPlannedLogic.PublishWeek(day))
			{
				TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
			}

			return Redirect("/rooster");
		}
	}
}
