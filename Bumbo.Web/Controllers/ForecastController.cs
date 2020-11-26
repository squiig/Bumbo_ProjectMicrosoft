using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bumbo.BusinessLogic;
using Bumbo.Web.ViewModels.Forecast;
using Bumbo.Web.ViewModels;
using Bumbo.DataAccess.Models;
//using Microsoft.AspNetCore.Identity;

namespace Bumbo.Web.Controllers
{
	public class ForecastController : Controller
	{
		private ForecastLogic _forecastLogic = new ForecastLogic();
		private CalendarLogic _calendarLogic = new CalendarLogic();
		//private readonly UserManager<IdentityUser> _userManager;
		private DateTime lookupDate;
		private bool saving;

		public ForecastController()
		{
			//_userManager = userManager;
			_forecastLogic = new ForecastLogic();
			_calendarLogic = new CalendarLogic();
			lookupDate = DateTime.Now;
			saving = false;
		}
		// GET: ForecastController
		public ActionResult Index()
		{
			return View();
		}

		// GET: ForecastController/Details/5
		public ActionResult Details(int id)
		{
			return View();
		}

		// GET: ForecastController/Create
		public ActionResult Create()
		{
			return View();
		}

		// POST: ForecastController/Create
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

		// GET: ForecastController/Edit/5
		public ActionResult Edit(int id)
		{
			WeeklyForecastViewModel temp = new WeeklyForecastViewModel();
			temp._week = _calendarLogic.GetWeekOfYear(lookupDate);
			temp._year = lookupDate.Year;
			temp._branchID = 1;
			temp.populate();
			temp.SetNormsAndOpeningHours();
			return View(temp);
		}

		// POST: ForecastController/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				saving = false;
				weeklyForecastViewModel.updateForecasts(1, saving);
				weeklyForecastViewModel.SetNormsAndOpeningHours();
				ModelState.Clear();
				return View(weeklyForecastViewModel);
			}
			catch
			{
				return View(new ErrorViewModel());
			}
		}

		// GET: ForecastController/Delete/5
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: ForecastController/Delete/5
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

		public ActionResult Save(int id, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				ModelState.Clear();
				saving = true;
				weeklyForecastViewModel.updateForecasts(1, saving);
				weeklyForecastViewModel.SetNormsAndOpeningHours();
				foreach (ForecastViewModel vm in weeklyForecastViewModel.weekForecast)
				{
					_forecastLogic.AddForecast(vm.BranchId, vm.Date, "kassa", vm.CustomersExpected, vm.ColiExpected, vm.EstimatedHoursKassa);
					_forecastLogic.AddForecast(vm.BranchId, vm.Date, "vers", vm.CustomersExpected, vm.ColiExpected, vm.EstimatedHoursVers);
					_forecastLogic.AddForecast(vm.BranchId, vm.Date, "vakkenvullen", vm.CustomersExpected, vm.ColiExpected, vm.EstimatedHoursVakkenvullen);
				}
				return View("Edit", weeklyForecastViewModel);
			}
			catch
			{
				return View(new ErrorViewModel());
			}
		}

		public ActionResult NextWeek(WeeklyForecastViewModel weeklyForecastViewModel)
		{
			lookupDate = _calendarLogic.GetDateTimeFromWeekNumber(weeklyForecastViewModel._week, weeklyForecastViewModel._year).AddDays(7);
			weeklyForecastViewModel._week = _calendarLogic.GetWeekOfYear(lookupDate);
			weeklyForecastViewModel._year = lookupDate.Year;
			weeklyForecastViewModel.populate();
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}

		public ActionResult PreviousWeek(WeeklyForecastViewModel weeklyForecastViewModel)
		{
			lookupDate = _calendarLogic.GetDateTimeFromWeekNumber(weeklyForecastViewModel._week, weeklyForecastViewModel._year).AddDays(-7);
			weeklyForecastViewModel._week = _calendarLogic.GetWeekOfYear(lookupDate);
			weeklyForecastViewModel._year = lookupDate.Year;
			weeklyForecastViewModel.populate();
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}

	}
}
