using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Constants = Bumbo.DataAccess.Helpers.Constants;

namespace Bumbo.Web.Controllers
{
	public class ScheduleController : Controller
	{
		private readonly ShiftPlannedLogic _shiftPlannedLogic;
		private readonly AvailabilityLogic _availabilityLogic;
		private readonly UserManager<IdentityUser> _userManager;

		public ScheduleController(UserManager<IdentityUser> userManager)
		{
			_shiftPlannedLogic = new ShiftPlannedLogic();
			_availabilityLogic = new AvailabilityLogic();
			_userManager = userManager;
		}

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		[Route("/rooster")]
		public IActionResult Index()
		{
			IdentityUser user = _userManager.GetUserAsync(User).Result;
			List<ShiftPlanned> shiftPlanned = _shiftPlannedLogic.GetShiftPlannedFromToday(user);
			ScheduleViewModel scheduleViewModel = new ScheduleViewModel();
			scheduleViewModel.AddWeeks(_shiftPlannedLogic.GetWeeksAndYear(shiftPlanned));
			return View(scheduleViewModel);
		}

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		[Route("/rooster/{weekNum}/{year}/{dayNum}")]
		public IActionResult Details(int weekNum, int year, int dayNum)
		{
			if (dayNum == 7 || dayNum > 7)
			{
				dayNum = 0;
			}
			else if (dayNum < 0)
			{
				dayNum = 6;
			}

			DateTime currentDay = _shiftPlannedLogic.GetFirstDayOfWeek(weekNum, year);
			currentDay = currentDay.AddDays(dayNum);
			List<ShiftPlanned> shiftsForToday = _shiftPlannedLogic.GetShiftsForDay(currentDay);
			IdentityUser user = _userManager.GetUserAsync(User).Result;
			List<Availability> availabilities = _availabilityLogic.GetAvailabilitiesForDay(currentDay, user);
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
				Employees = null
			};
			scheduleDetailsViewModel.RemoveEmptyDate();
			scheduleDetailsViewModel.RemoveEmployeeAvailable();
			return View(scheduleDetailsViewModel);
		}

		[HttpPost]
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		[Route("/rooster/create")]
		public IActionResult Create()
		{
			IdentityUser user = _userManager.GetUserAsync(User).Result;
			if (!_shiftPlannedLogic.CreateShiftForNewWeek(user))
			{
				TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
			}

			return Redirect("/rooster");
		}

		[Route("/rooster/publish/{weekNummer}/{year}")]
		public IActionResult Publish(int weekNummer, int year)
		{
			DateTime day = _shiftPlannedLogic.GetFirstDayOfWeek(weekNummer, year);
			if (!_shiftPlannedLogic.PublishShift(day))
			{
				TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
			}

			return Redirect("/rooster");
		}
	}
}
