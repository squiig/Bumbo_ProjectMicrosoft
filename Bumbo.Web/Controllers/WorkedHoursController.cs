using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess.Models;
using Bumbo.Web.Helpers;
using Bumbo.Web.ViewModels.Schedule;
using Bumbo.Web.ViewModels.WorkedHours;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
	public class WorkedHoursController : Controller
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly WorkedHoursLogic _workedHoursLogic;
		private readonly CalendarLogic _calendarLogic;
		private ShiftWorkedLogic _shiftWorkedLogic;

		public WorkedHoursController(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_workedHoursLogic = new WorkedHoursLogic();
			_calendarLogic = new CalendarLogic();
			_shiftWorkedLogic = new ShiftWorkedLogic();
		}

		[Route("/gewerkte-uren")]
		public IActionResult index()
		{
			IdentityUser user = _userManager.FindByNameAsync(User.Identity.Name).Result;
			List<ShiftWorked> shiftsWorked = _workedHoursLogic.GetShiftsWorked(user);
			IndexViewModel scheduleViewModel = new IndexViewModel();
			scheduleViewModel.AddWeeks(_workedHoursLogic.GetWeeksAndYear(shiftsWorked));
			return View(scheduleViewModel);
		}

		[Route("/gewerkte-uren/{weekNum}/{year}/{dayNum}")]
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

			DateTime currentDay = _calendarLogic.GetFirstDayOfWeek(weekNum, year);
			currentDay = currentDay.AddDays(dayNum);
			List<ShiftWorked> shiftsWorkedForToday = _workedHoursLogic.GetShiftsWorkedForDay(currentDay);

			DetailsViewModel detailsViewModel = new DetailsViewModel
			{
				Day = currentDay,
				ShiftsWorked = shiftsWorkedForToday,
				CurrentDay = dayNum,
				Week = weekNum,
				Year = year,
				NextDay = dayNum + 1,
				PrevDay = dayNum - 1,
			};


			return View(detailsViewModel);
		}

		[Route("/gewerkte-uren/edit")]
		public IActionResult Edit(DetailsViewModel shiftWorked)
		{
			if (!_shiftWorkedLogic.EditShiftWorked(shiftWorked.EditShift))
			{
				TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
			}

			string redirect = $"/gewerkte-uren/{shiftWorked.Week}/{shiftWorked.Year}/{shiftWorked.CurrentDay}";
			return Redirect(redirect);

		}

		[Route("/gewerkte-uren/lock/{weekNum}/{year}/{dayNum}/{departmentName}")]
		public IActionResult LockShifts(int weekNum, int year, int dayNum, string departmentName)
		{
			DateTime currentDay = _calendarLogic.GetFirstDayOfWeek(weekNum, year);
			currentDay = currentDay.AddDays(dayNum);
			List<ShiftWorked> shiftsWorkedForToday = _workedHoursLogic.GetShiftsWorkedForDay(currentDay);
			_shiftWorkedLogic.LockShifts(shiftsWorkedForToday, departmentName);

			string redirect = $"/gewerkte-uren/{weekNum}/{year}/{dayNum}";
			return Redirect(redirect);

		}
	}

}
