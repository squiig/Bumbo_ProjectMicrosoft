using Bumbo.BusinessLogic;
using Bumbo.DataAccess.Helpers;
using Bumbo.Web.ViewModels;
using Bumbo.Web.ViewModels.Availabilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class EmployeeAvailabilitiesController : Controller
	{
		private readonly CalendarLogic _calendarLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly EmployeeAvailabilityLogic _employeeAvailabilityLogic;
		private readonly UserManager<IdentityUser> _userManager;

		public EmployeeAvailabilitiesController(UserManager<IdentityUser> userManager)
		{
			_calendarLogic = new CalendarLogic();
			_employeeLogic = new EmployeeLogic();
			_userManager = userManager;
			_employeeAvailabilityLogic = new EmployeeAvailabilityLogic(_userManager);
		}

		#region Index-Details
		// GET: AvailabilitiesController
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/beschikbaarheid/{week}/{year}")]
		public ActionResult Index(int week, int year)
		{
			CalendarViewModel calendarViewModel = new CalendarViewModel();
			if (week == 0)
			{
				calendarViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(DateTime.Now);
			}
			else
			{
				calendarViewModel.Week = week;
			}
			if (year == 0)
			{
				calendarViewModel.Year = DateTime.Now.Year;
			}
			else
			{
				calendarViewModel.Year = year;
			}
			calendarViewModel.NextTenWeeks = _calendarLogic.GetNextTenWeeks();
			calendarViewModel.DaysOfWeek = _calendarLogic.GetDaysOfWeek(calendarViewModel.Week, calendarViewModel.Year);
			return View(calendarViewModel);
		}

		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/beschikbaarheid/vorige/{week}/{year}")]
		public ActionResult IndexPrevious(int week, int year)
		{
			CalendarViewModel calendarViewModel = new CalendarViewModel();
			DateTime temp = _calendarLogic.GetFirstDayOfWeek(week, year).AddDays(-7);
			calendarViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(temp);
			calendarViewModel.Year = temp.Year;
			calendarViewModel.NextTenWeeks = _calendarLogic.GetNextTenWeeks();
			calendarViewModel.DaysOfWeek = _calendarLogic.GetDaysOfWeek(calendarViewModel.Week, calendarViewModel.Year);

			return View("Index", calendarViewModel);
		}

		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/beschikbaarheid/volgende/{week}/{year}")]
		public ActionResult IndexNext(int week, int year)
		{
			CalendarViewModel calendarViewModel = new CalendarViewModel();
			DateTime temp = _calendarLogic.GetFirstDayOfWeek(week, year).AddDays(7);
			calendarViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(temp);
			calendarViewModel.Year = temp.Year;
			calendarViewModel.NextTenWeeks = _calendarLogic.GetNextTenWeeks();
			calendarViewModel.DaysOfWeek = _calendarLogic.GetDaysOfWeek(calendarViewModel.Week, calendarViewModel.Year);

			return View("Index", calendarViewModel);
		}

		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/dagBeschikbaarheid/{day}")]
		public ActionResult Details(long day)
		{
			EmployeeAvailabilityLogic availabilityLogic = new EmployeeAvailabilityLogic(_userManager);
			DailyAvailabilitiesViewModel availabilitiesViewModel = new DailyAvailabilitiesViewModel();
			CalendarViewModel calendarViewModel = new CalendarViewModel();
			availabilitiesViewModel.Date = new DateTime(day);
			availabilitiesViewModel.EmployeeId = _employeeLogic.GetEmployeeByUserId(_userManager.GetUserId(User)).Id;
			availabilitiesViewModel.populate();
			availabilitiesViewModel.CalendarViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(availabilitiesViewModel.Date);
			List<DateTime> availabilitiesStart;
			List<DateTime> availabilitiesEnd;
			List<DateTime> schoolSchedulesStart;
			List<DateTime> schoolSchedulesEnd;
			availabilityLogic.GetAvailabilitiesForDay(availabilitiesViewModel.Date, availabilitiesViewModel.EmployeeId, out availabilitiesStart, out availabilitiesEnd);
			availabilityLogic.GetSchoolScheduleForDay(availabilitiesViewModel.Date, availabilitiesViewModel.EmployeeId, out schoolSchedulesStart, out schoolSchedulesEnd);
			availabilitiesViewModel.FillAvailabilitiesAndSchoolSchedules(availabilitiesStart, availabilitiesEnd, schoolSchedulesStart, schoolSchedulesEnd);

			return View(availabilitiesViewModel);
		}
		#endregion

		#region Create
		// GET: AvailabilitiesController/Create
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/beschikbaarheidToevoegen/{date}/{employeeId}")]
		public ActionResult CreateAvailability(long date, string employeeId)
		{
			AvailabilityViewModel availabilityViewModel = new AvailabilityViewModel();
			availabilityViewModel.Start = new DateTime(date).Date;
			availabilityViewModel.End = new DateTime(date).Date;
			availabilityViewModel.EmployeeId = employeeId;
			availabilityViewModel.Repeat = 1;
			availabilityViewModel.SetDateString();
			return View(availabilityViewModel);
		}

		// POST: AvailabilitiesController/Create
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[ValidateAntiForgeryToken]
		[HttpPost, ActionName("CreateA")]
		public ActionResult CreateAvailability(IFormCollection collection, AvailabilityViewModel availabilityViewModel)
		{
			try
			{
				availabilityViewModel.Start += TimeSpan.Parse(collection["Start"][1]);
				availabilityViewModel.End += TimeSpan.Parse(collection["End"][1]);
				availabilityViewModel.Repeat = int.Parse(collection["Repeat"][0]);
				for (int i = 0; i < availabilityViewModel.Repeat; i++)
				{
					_employeeAvailabilityLogic.AddAvailability(availabilityViewModel.Start, availabilityViewModel.End, availabilityViewModel.EmployeeId);
					availabilityViewModel.Start = availabilityViewModel.Start.AddDays(7);
					availabilityViewModel.End = availabilityViewModel.End.AddDays(7);
				}
				return RedirectToAction("Details", new { day = DateTime.Parse(collection["Start"][0]).Ticks });
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Create
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/schoolroosterToevoegen/{date}/{employeeId}")]
		public ActionResult CreateSchoolSchedule(long date, string employeeId)
		{
			SchoolScheduleViewModel schoolScheduleViewModel = new SchoolScheduleViewModel();
			schoolScheduleViewModel.Start = new DateTime(date).Date;
			schoolScheduleViewModel.End = new DateTime(date).Date;
			schoolScheduleViewModel.EmployeeId = employeeId;
			schoolScheduleViewModel.Repeat = 1;
			schoolScheduleViewModel.SetDateString();
			return View(schoolScheduleViewModel);
		}

		// POST: AvailabilitiesController/Create
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[HttpPost, ActionName("CreateS")]
		[ValidateAntiForgeryToken]
		public ActionResult CreateSchoolSchedule(IFormCollection collection, SchoolScheduleViewModel schoolScheduleViewModel)
		{
			try
			{
				schoolScheduleViewModel.Start += TimeSpan.Parse(collection["Start"][1]);
				schoolScheduleViewModel.End += TimeSpan.Parse(collection["End"][1]);
				schoolScheduleViewModel.Repeat = int.Parse(collection["Repeat"][0]);
				for (int i = 0; i < schoolScheduleViewModel.Repeat; i++)
				{
					_employeeAvailabilityLogic.AddSchoolSchedule(schoolScheduleViewModel.Start, schoolScheduleViewModel.End, schoolScheduleViewModel.EmployeeId);
					schoolScheduleViewModel.Start = schoolScheduleViewModel.Start.AddDays(7);
					schoolScheduleViewModel.End = schoolScheduleViewModel.End.AddDays(7);
				}
				return RedirectToAction("Details", new { day = DateTime.Parse(collection["Start"][0]).Ticks });
			}
			catch
			{
				return View();
			}
		}
		#endregion

		#region Edit
		// GET: AvailabilitiesController/Edit/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/beschikbaarheidAanpassen/{start}/{end}/{employeeId}")]
		public ActionResult EditAvailability(int id, long start, long end, string employeeId)
		{
			AvailabilityViewModel availabilityViewModel = new AvailabilityViewModel();
			availabilityViewModel.EmployeeId = employeeId;
			availabilityViewModel.Start = new DateTime(start);
			availabilityViewModel.End = new DateTime(end);
			availabilityViewModel.SetDateString();
			TempData.Clear();
			TempData.Add("oldStart", new DateTime(start));
			TempData.Add("oldEnd", new DateTime(end));
			return View(availabilityViewModel);
		}

		// POST: AvailabilitiesController/Edit/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[HttpPost, ActionName("EditA")]
		[ValidateAntiForgeryToken]
		public ActionResult EditAvailability(int id, IFormCollection collection, AvailabilityViewModel availabilityViewModel)
		{
			try
			{
				availabilityViewModel.Start = new DateTime(long.Parse(collection["Start"][0])).Date + TimeSpan.Parse(collection["Start"][1]);
				availabilityViewModel.End = new DateTime(long.Parse(collection["End"][0])).Date + TimeSpan.Parse(collection["End"][1]);

				_employeeAvailabilityLogic.UpdateAvailability((DateTime)TempData["oldStart"], (DateTime)TempData["oldEnd"], availabilityViewModel.Start, availabilityViewModel.End, availabilityViewModel.EmployeeId);
				TempData.Clear();
				return RedirectToAction("Details", new { day = availabilityViewModel.Start.Ticks });
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Edit/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/schoolroosterAanpassen/{start}/{end}/{employeeId}")]
		public ActionResult EditSchoolSchedule(int id, long start, long end, string employeeId)
		{
			SchoolScheduleViewModel schoolScheduleViewModel = new SchoolScheduleViewModel();
			schoolScheduleViewModel.EmployeeId = employeeId;
			schoolScheduleViewModel.Start = new DateTime(start);
			schoolScheduleViewModel.End = new DateTime(end);
			schoolScheduleViewModel.SetDateString();
			TempData.Clear();
			TempData.Add("oldStart", new DateTime(start));
			TempData.Add("oldEnd", new DateTime(end));
			return View(schoolScheduleViewModel);
		}

		// POST: AvailabilitiesController/Edit/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[HttpPost, ActionName("EditS")]
		[ValidateAntiForgeryToken]
		public ActionResult EditSchoolSchedule(int id, IFormCollection collection, SchoolScheduleViewModel schoolScheduleViewModel)
		{
			try
			{
				schoolScheduleViewModel.Start = new DateTime(long.Parse(collection["Start"][0])).Date + TimeSpan.Parse(collection["Start"][1]);
				schoolScheduleViewModel.End = new DateTime(long.Parse(collection["End"][0])).Date + TimeSpan.Parse(collection["End"][1]);

				_employeeAvailabilityLogic.UpdateSchoolSchedule((DateTime)TempData["oldStart"], (DateTime)TempData["oldEnd"], schoolScheduleViewModel.Start, schoolScheduleViewModel.End, schoolScheduleViewModel.EmployeeId);
				TempData.Clear();
				return RedirectToAction("Details", new { day = schoolScheduleViewModel.Start.Ticks });
			}
			catch
			{
				return View();
			}
		}
		#endregion

		#region Delete
		// GET: AvailabilitiesController/Delete/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/beschikbaarheidVerwijderen/{start}/{end}/{employeeId}")]
		public ActionResult DeleteAvailability(int id, long start, long end, string employeeId)
		{
			AvailabilityViewModel availabilityViewModel = new AvailabilityViewModel();
			availabilityViewModel.EmployeeId = employeeId;
			availabilityViewModel.Start = new DateTime(start);
			availabilityViewModel.End = new DateTime(end);
			availabilityViewModel.SetDateString();
			return View(availabilityViewModel);
		}

		// POST: AvailabilitiesController/Delete/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[HttpPost, ActionName("DeleteA")]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteAvailability(int id, IFormCollection collection, AvailabilityViewModel availabilityViewModel)
		{
			try
			{
				availabilityViewModel.Start = new DateTime(long.Parse(collection["Start"][0]));
				availabilityViewModel.End = new DateTime(long.Parse(collection["End"][0]));
				_employeeAvailabilityLogic.DeleteAvailability(availabilityViewModel.Start, availabilityViewModel.End, availabilityViewModel.EmployeeId);
				return RedirectToAction("Details", new { day = availabilityViewModel.Start.Ticks });
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Delete/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[Route("/schoolroosterVerwijderen/{start}/{end}/{employeeId}")]
		public ActionResult DeleteSchoolSchedule(int id, long start, long end, string employeeId)
		{
			SchoolScheduleViewModel schoolScheduleViewModel = new SchoolScheduleViewModel();
			schoolScheduleViewModel.EmployeeId = employeeId;
			schoolScheduleViewModel.Start = new DateTime(start);
			schoolScheduleViewModel.End = new DateTime(end);
			schoolScheduleViewModel.SetDateString();
			return View(schoolScheduleViewModel);
		}

		// POST: AvailabilitiesController/Delete/5
		[Authorize(Roles = Constants.EMPLOYEE_ROLE)]
		[HttpPost, ActionName("DeleteS")]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteSchoolSchedule(int id, IFormCollection collection, SchoolScheduleViewModel schoolScheduleViewModel)
		{
			try
			{
				schoolScheduleViewModel.Start = new DateTime(long.Parse(collection["Start"][0]));
				schoolScheduleViewModel.End = new DateTime(long.Parse(collection["End"][0]));
				_employeeAvailabilityLogic.DeleteSchoolSchedule(schoolScheduleViewModel.Start, schoolScheduleViewModel.End, schoolScheduleViewModel.EmployeeId);
				return RedirectToAction("Details", new { day = schoolScheduleViewModel.Start.Ticks });
			}
			catch
			{
				return View();
			}
		}
		#endregion
	}
}
