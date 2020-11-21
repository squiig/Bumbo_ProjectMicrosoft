using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bumbo.BusinessLogic;
using Bumbo.Web.ViewModels.Forecast;

namespace Bumbo.Web.Controllers
{
	public class ForecastController : Controller
	{
		private ForecastLogic _forecastLogic = new ForecastLogic();
		private CalendarLogic _calendarLogic = new CalendarLogic();

		public ForecastController()
		{
			_forecastLogic = new ForecastLogic();
			_calendarLogic = new CalendarLogic();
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
			temp._branchID = id;
			temp.populate();
			return View(temp);
		}

		// POST: ForecastController/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				ModelState.Clear();
				weeklyForecastViewModel.updateForecasts(id);
				return View(weeklyForecastViewModel);
			}
			catch
			{
				return View();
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

	}
}
