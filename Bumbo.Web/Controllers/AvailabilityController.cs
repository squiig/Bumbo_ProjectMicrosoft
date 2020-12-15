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
using Bumbo.BusinessLogic.Helpers;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;
using Roles = Bumbo.BusinessLogic.Helpers.Roles;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class AvailabilityController : Controller
	{
		private readonly CalendarLogic _calendarLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly AvailabilityLogic _availabilityLogic;
		private readonly UserManager<IdentityUser> _userManager;

		public AvailabilityController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_calendarLogic = new CalendarLogic();
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
			_userManager = userManager;
			_availabilityLogic = new AvailabilityLogic(userManager, roleManager);
		}

		#region Index-Details
		// GET: AvailabilitiesController
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/beschikbaarheid/{year}/{week}")]
		public ActionResult Index(int year, int week)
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

			calendarViewModel.ComingWeeks = _calendarLogic.GetComingWeeks();
			calendarViewModel.DaysOfWeek = _calendarLogic.GetDaysOfWeek(calendarViewModel.Week, calendarViewModel.Year);
			return View(calendarViewModel);
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/beschikbaarheid/vorige/{year}/{week}")]
		public ActionResult IndexPrevious(int week, int year)
		{
			DateTime previousWeek = _calendarLogic.GetFirstDayOfWeek(week, year).AddDays(-7);
			CalendarViewModel calendarViewModel = new CalendarViewModel
			{
				Week = _calendarLogic.GetIso8601WeekOfYear(previousWeek),
				Year = previousWeek.Year,
				ComingWeeks = _calendarLogic.GetComingWeeks()
			};
			calendarViewModel.DaysOfWeek = _calendarLogic.GetDaysOfWeek(calendarViewModel.Week, calendarViewModel.Year);

			return View("Index", calendarViewModel);
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/beschikbaarheid/volgende/{year}/{week}")]
		public ActionResult IndexNext(int year, int week)
		{
			DateTime nextWeek = _calendarLogic.GetFirstDayOfWeek(week, year).AddDays(7);
			CalendarViewModel calendarViewModel = new CalendarViewModel
			{
				Week = _calendarLogic.GetIso8601WeekOfYear(nextWeek),
				Year = nextWeek.Year,
				ComingWeeks = _calendarLogic.GetComingWeeks(),
			};
			calendarViewModel.DaysOfWeek = _calendarLogic.GetDaysOfWeek(calendarViewModel.Week, calendarViewModel.Year);

			return View("Index", calendarViewModel);
		}

		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/dagBeschikbaarheid/{year}/{month}/{day}")]
		public ActionResult Details(int year, int month, int day)
		{
			DailyAvailabilitiesViewModel availabilitiesViewModel = new DailyAvailabilitiesViewModel();
			availabilitiesViewModel.Date = new DateTime(year, month, day);
			availabilitiesViewModel.EmployeeId = _employeeLogic.GetEmployeeByUserId(_userManager.GetUserId(User)).Id;
			availabilitiesViewModel.Populate();
			availabilitiesViewModel.CalendarViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(availabilitiesViewModel.Date);

			_availabilityLogic.GetEmployeeAvailabilitiesForDay(availabilitiesViewModel.Date, availabilitiesViewModel.EmployeeId, out List<DateTime> availabilitiesStart, out List<DateTime> availabilitiesEnd);
			_availabilityLogic.GetEmployeeSchoolScheduleForDay(availabilitiesViewModel.Date, availabilitiesViewModel.EmployeeId, out List<DateTime> schoolSchedulesStart, out List<DateTime> schoolSchedulesEnd);

			availabilitiesViewModel.FillAvailabilitiesAndSchoolSchedules(availabilitiesStart, availabilitiesEnd, schoolSchedulesStart, schoolSchedulesEnd);

			return View(availabilitiesViewModel);
		}
		#endregion

		#region Create
		// GET: AvailabilitiesController/Create
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/beschikbaarheidToevoegen/{employeeId}/{year}/{month}/{day}")]
		public ActionResult CreateAvailability(string employeeId, int year, int month, int day)
		{
			DateTime date = new DateTime(year, month, day);
			AvailabilityViewModel availabilityViewModel = new AvailabilityViewModel
			{
				Start = date,
				End = date,
				EmployeeId = employeeId,
				Repeat = 1
			};
			availabilityViewModel.SetDateString();
			return View(availabilityViewModel);
		}

		// POST: AvailabilitiesController/Create
		[Authorize(Roles = Roles.EMPLOYEE)]
		[ValidateAntiForgeryToken]
		[HttpPost, ActionName("CreateA")]
		public ActionResult CreateAvailability(IFormCollection collection, AvailabilityViewModel availabilityViewModel)
		{
			try
			{
				DateTime date = DateTime.Parse(collection["Start"][0]);
				availabilityViewModel.Start += TimeSpan.Parse(collection["Start"][1]);
				availabilityViewModel.End += TimeSpan.Parse(collection["End"][1]);
				availabilityViewModel.Repeat = int.Parse(collection["Repeat"][0]);
				for (int i = 0; i < availabilityViewModel.Repeat; i++)
				{
					_availabilityLogic.AddAvailability(availabilityViewModel.Start, availabilityViewModel.End, availabilityViewModel.EmployeeId);
					availabilityViewModel.Start = availabilityViewModel.Start.AddDays(7);
					availabilityViewModel.End = availabilityViewModel.End.AddDays(7);
				}
				return RedirectToAction("Details", new { year = date.Year, month = date.Month, day = date.Day });
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Create
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/schoolroosterToevoegen/{employeeId}/{year}/{month}/{day}")]
		public ActionResult CreateSchoolSchedule(string employeeId, int year, int month, int day)
		{
			DateTime date = new DateTime(year, month, day);
			SchoolScheduleViewModel schoolScheduleViewModel = new SchoolScheduleViewModel
			{
				Start = date,
				End = date,
				EmployeeId = employeeId,
				Repeat = 1
			};
			schoolScheduleViewModel.SetDateString();
			return View(schoolScheduleViewModel);
		}

		// POST: AvailabilitiesController/Create
		[Authorize(Roles = Roles.EMPLOYEE)]
		[HttpPost, ActionName("CreateS")]
		[ValidateAntiForgeryToken]
		public ActionResult CreateSchoolSchedule(IFormCollection collection, SchoolScheduleViewModel schoolScheduleViewModel)
		{
			try
			{
				DateTime date = DateTime.Parse(collection["Start"][0]);
				schoolScheduleViewModel.Start += TimeSpan.Parse(collection["Start"][1]);
				schoolScheduleViewModel.End += TimeSpan.Parse(collection["End"][1]);
				schoolScheduleViewModel.Repeat = int.Parse(collection["Repeat"][0]);
				for (int i = 0; i < schoolScheduleViewModel.Repeat; i++)
				{
					_availabilityLogic.AddSchoolSchedule(schoolScheduleViewModel.Start, schoolScheduleViewModel.End, schoolScheduleViewModel.EmployeeId);
					schoolScheduleViewModel.Start = schoolScheduleViewModel.Start.AddDays(7);
					schoolScheduleViewModel.End = schoolScheduleViewModel.End.AddDays(7);
				}
				return RedirectToAction("Details", new { year = date.Year, month = date.Month, day = date.Day });
			}
			catch
			{
				return View();
			}
		}
		#endregion

		#region Edit
		// GET: AvailabilitiesController/Edit/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/beschikbaarheidAanpassen/{employeeId}/{year}/{month}/{day}/{startHour}-{startMinute}-{endHour}-{endMinute}")]
		public ActionResult EditAvailability(int id, string employeeId, int year, int month, int day, int startHour, int startMinute, int endHour, int endMinute)
		{
			AvailabilityViewModel availabilityViewModel = new AvailabilityViewModel
			{
				EmployeeId = employeeId,
				Start = new DateTime(year, month, day, startHour, startMinute, 0),
				End = new DateTime(year, month, day, endHour, endMinute, 0)
			};
			availabilityViewModel.SetDateString();
			TempData.Clear();
			TempData.Add("oldStart", availabilityViewModel.Start);
			TempData.Add("oldEnd", availabilityViewModel.End);
			return View(availabilityViewModel);
		}

		// POST: AvailabilitiesController/Edit/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[HttpPost, ActionName("EditA")]
		[ValidateAntiForgeryToken]
		public ActionResult EditAvailability(int id, IFormCollection collection, AvailabilityViewModel availabilityViewModel)
		{
			try
			{
				availabilityViewModel.Start = DateTime.Parse(collection["Start"][0]).Date + TimeSpan.Parse(collection["Start"][1]);
				availabilityViewModel.End = DateTime.Parse(collection["End"][0]).Date + TimeSpan.Parse(collection["End"][1]);

				_availabilityLogic.UpdateAvailability((DateTime)TempData["oldStart"], (DateTime)TempData["oldEnd"], availabilityViewModel.Start, availabilityViewModel.End, availabilityViewModel.EmployeeId);
				TempData.Clear();
				return RedirectToAction("Details", new { year = availabilityViewModel.Start.Year, month = availabilityViewModel.Start.Month, day = availabilityViewModel.Start.Day });
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Edit/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/schoolroosterAanpassen/{employeeId}/{year}/{month}/{day}/{startHour}-{startMinute}-{endHour}-{endMinute}")]
		public ActionResult EditSchoolSchedule(int id, string employeeId, int year, int month, int day, int startHour, int startMinute, int endHour, int endMinute)
		{
			SchoolScheduleViewModel schoolScheduleViewModel = new SchoolScheduleViewModel
			{
				EmployeeId = employeeId,
				Start = new DateTime(year, month, day, startHour, startMinute, 0),
				End = new DateTime(year, month, day, endHour, endMinute, 0)
			};
			schoolScheduleViewModel.SetDateString();
			TempData.Clear();
			TempData.Add("oldStart", schoolScheduleViewModel.Start);
			TempData.Add("oldEnd", schoolScheduleViewModel.End);
			return View(schoolScheduleViewModel);
		}

		// POST: AvailabilitiesController/Edit/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[HttpPost, ActionName("EditS")]
		[ValidateAntiForgeryToken]
		public ActionResult EditSchoolSchedule(int id, IFormCollection collection, SchoolScheduleViewModel schoolScheduleViewModel)
		{
			try
			{
				schoolScheduleViewModel.Start = DateTime.Parse(collection["Start"][0]).Date + TimeSpan.Parse(collection["Start"][1]);
				schoolScheduleViewModel.End = DateTime.Parse(collection["End"][0]).Date + TimeSpan.Parse(collection["End"][1]);

				_availabilityLogic.UpdateSchoolSchedule((DateTime)TempData["oldStart"], (DateTime)TempData["oldEnd"], schoolScheduleViewModel.Start, schoolScheduleViewModel.End, schoolScheduleViewModel.EmployeeId);
				TempData.Clear();
				return RedirectToAction("Details", new { year = schoolScheduleViewModel.Start.Year, month = schoolScheduleViewModel.Start.Month, day = schoolScheduleViewModel.Start.Day });
			}
			catch
			{
				return View();
			}
		}
		#endregion

		#region Delete
		// GET: AvailabilitiesController/Delete/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/beschikbaarheidVerwijderen/{employeeId}/{year}/{month}/{day}/{startHour}-{startMinute}-{endHour}-{endMinute}")]
		public ActionResult DeleteAvailability(int id, string employeeId, int year, int month, int day, int startHour, int startMinute, int endHour, int endMinute)
		{
			AvailabilityViewModel availabilityViewModel = new AvailabilityViewModel
			{
				EmployeeId = employeeId,
				Start = new DateTime(year, month, day, startHour, startMinute, 0),
				End = new DateTime(year, month, day, endHour, endMinute, 0)
			};
			availabilityViewModel.SetDateString();
			return View(availabilityViewModel);
		}

		// POST: AvailabilitiesController/Delete/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[HttpPost, ActionName("DeleteA")]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteAvailability(int id, IFormCollection collection, AvailabilityViewModel availabilityViewModel)
		{
			try
			{
				availabilityViewModel.Start = DateTime.Parse(collection["Start"][0]);
				availabilityViewModel.End = DateTime.Parse(collection["End"][0]);
				_availabilityLogic.DeleteAvailability(availabilityViewModel.Start, availabilityViewModel.End, availabilityViewModel.EmployeeId);
				return RedirectToAction("Details", new { year = availabilityViewModel.Start.Year, month = availabilityViewModel.Start.Month, day = availabilityViewModel.Start.Day });
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Delete/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[Route("/schoolroosterVerwijderen/{employeeId}/{year}/{month}/{day}/{startHour}-{startMinute}-{endHour}-{endMinute}")]
		public ActionResult DeleteSchoolSchedule(int id, string employeeId, int year, int month, int day, int startHour, int startMinute, int endHour, int endMinute)
		{
			SchoolScheduleViewModel schoolScheduleViewModel = new SchoolScheduleViewModel
			{
				EmployeeId = employeeId,
				Start = new DateTime(year, month, day, startHour, startMinute, 0),
				End = new DateTime(year, month, day, endHour, endMinute, 0)
			};
			schoolScheduleViewModel.SetDateString();
			return View(schoolScheduleViewModel);
		}

		// POST: AvailabilitiesController/Delete/5
		[Authorize(Roles = Roles.EMPLOYEE)]
		[HttpPost, ActionName("DeleteS")]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteSchoolSchedule(int id, IFormCollection collection, SchoolScheduleViewModel schoolScheduleViewModel)
		{
			try
			{
				schoolScheduleViewModel.Start = DateTime.Parse(collection["Start"][0]);
				schoolScheduleViewModel.End = DateTime.Parse(collection["End"][0]);
				_availabilityLogic.DeleteSchoolSchedule(schoolScheduleViewModel.Start, schoolScheduleViewModel.End, schoolScheduleViewModel.EmployeeId);
				return RedirectToAction("Details", new { year = schoolScheduleViewModel.Start.Year, month = schoolScheduleViewModel.Start.Month, day = schoolScheduleViewModel.Start.Day });
			}
			catch
			{
				return View();
			}
		}
		#endregion
	}
}
