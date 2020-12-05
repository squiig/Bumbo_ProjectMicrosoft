using Bumbo.BusinessLogic;
using Bumbo.Web.ViewModels.Availabilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Controllers
{
	public class EmployeeAvailabilitiesController : Controller
	{
		private readonly CalendarLogic _calendarLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly UserManager<IdentityUser> _userManager;

		public EmployeeAvailabilitiesController(UserManager<IdentityUser> userManager)
		{
			_calendarLogic = new CalendarLogic();
			_employeeLogic = new EmployeeLogic();
			_userManager = userManager;
		}

		// GET: AvailabilitiesController
		[Route("/beschikbaarheid/{week}/{year}")]
		public ActionResult Index(int week, int year)
		{
			if (week == 0)
			{
				ViewBag.week = _calendarLogic.GetIso8601WeekOfYear(DateTime.Now);
			}
			else
			{
				ViewBag.week = week;
			}
			if (year == 0)
			{
				ViewBag.year = DateTime.Now.Year;
			}
			else
			{
				ViewBag.year = year;
			}
			return View(_calendarLogic);
		}

		[Route("/beschikbaarheid/vorige/{week}/{year}")]
		public ActionResult IndexPrevious(int week, int year)
		{
			DateTime temp = _calendarLogic.GetFirstDayOfWeek(week, year).AddDays(-7);
			ViewBag.week = _calendarLogic.GetIso8601WeekOfYear(temp);
			ViewBag.year = temp.Year;

			return View("Index", _calendarLogic);
		}

		[Route("/beschikbaarheid/volgende/{week}/{year}")]
		public ActionResult IndexNext(int week, int year)
		{
			DateTime temp = _calendarLogic.GetFirstDayOfWeek(week, year).AddDays(7);
			ViewBag.week = _calendarLogic.GetIso8601WeekOfYear(temp);
			ViewBag.year = temp.Year;

			return View("Index", _calendarLogic);
		}

		[Route("/dagBeschikbaarheid/{day}")]
		public ActionResult Details(DateTime day)
		{
			DailyAvailabilitiesViewModel availabilitiesViewModel = new DailyAvailabilitiesViewModel();
			availabilitiesViewModel.Date = day;
			availabilitiesViewModel.EmployeeId = _employeeLogic.GetEmployeeByUserId(_userManager.GetUserId(User)).Id;
			availabilitiesViewModel.populate(_userManager);

			return View(availabilitiesViewModel);
		}

		

		// GET: AvailabilitiesController/Create
		public ActionResult Create()
		{
			return View();
		}

		// POST: AvailabilitiesController/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Create(IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Edit/5
		public ActionResult Edit(int id)
		{
			return View();
		}

		// POST: AvailabilitiesController/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: AvailabilitiesController/Delete/5
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: AvailabilitiesController/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Delete(int id, IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}
	}
}
