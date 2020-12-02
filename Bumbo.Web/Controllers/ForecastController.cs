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
using Microsoft.AspNetCore.Identity;
using Bumbo.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Bumbo.DataAccess.Helpers;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class ForecastController : Controller
	{
		private ForecastLogic _forecastLogic;
		private CalendarLogic _calendarLogic;
		private readonly UserManager<IdentityUser> _userManager;
		private DateTime lookupDate;
		private bool saving;
		private int _branchID;

		public ForecastController(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_forecastLogic = new ForecastLogic(_userManager);
			_calendarLogic = new CalendarLogic();
			lookupDate = DateTime.Now;
			saving = false;
			//_branchID = _forecastLogic.GetUserBranchID(User);
		}
		// GET: ForecastController
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult Index()
		{
			return View();
		}

		// GET: ForecastController/Details/5
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult Details(int id)
		{
			return View();
		}

		// GET: ForecastController/Create
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult Create()
		{
			return View();
		}

		// POST: ForecastController/Create
		[Authorize(Roles = Constants.MANAGER_ROLE)]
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
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult Edit(int id)
		{
			_branchID = _forecastLogic.GetUserBranchID(User);
			WeeklyForecastViewModel temp = new WeeklyForecastViewModel();
			temp.Week = _calendarLogic.GetIso8601WeekOfYear(lookupDate);
			temp.Year = lookupDate.Year;
			temp.BranchId = _branchID;
			temp.Populate();
			temp.SetNormsAndOpeningHours();
			return View(temp);
		}

		// POST: ForecastController/Edit/5
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				saving = false;
				_branchID = _forecastLogic.GetUserBranchID(User);
				weeklyForecastViewModel.UpdateForecasts(_branchID, saving);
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
		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: ForecastController/Delete/5
		[Authorize(Roles = Constants.MANAGER_ROLE)]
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

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult Save(int id, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				ModelState.Clear();
				saving = true;
				_branchID = _forecastLogic.GetUserBranchID(User);
				weeklyForecastViewModel.UpdateForecasts(_branchID, saving);
				weeklyForecastViewModel.SetNormsAndOpeningHours();
				foreach (ForecastViewModel vm in weeklyForecastViewModel.WeekForecast)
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

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult NextWeek(WeeklyForecastViewModel weeklyForecastViewModel)
		{
			lookupDate = _calendarLogic.GetDateTimeFromWeekNumber(weeklyForecastViewModel.Week, weeklyForecastViewModel.Year).AddDays(7);
			weeklyForecastViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(lookupDate);
			weeklyForecastViewModel.Year = lookupDate.Year;
			weeklyForecastViewModel.Populate();
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		public ActionResult PreviousWeek(WeeklyForecastViewModel weeklyForecastViewModel)
		{
			lookupDate = _calendarLogic.GetDateTimeFromWeekNumber(weeklyForecastViewModel.Week, weeklyForecastViewModel.Year).AddDays(-7);
			weeklyForecastViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(lookupDate);
			weeklyForecastViewModel.Year = lookupDate.Year;
			weeklyForecastViewModel.Populate();
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}

		[Authorize(Roles = Constants.MANAGER_ROLE)]
		[Route("/prognose/{curWeek}/{curYear}/{week}/{year}")]
		public ActionResult CopyWeek(WeeklyForecastViewModel weeklyForecastViewModel,int curWeek, int curYear, int week, int year)
		{
			weeklyForecastViewModel.BranchId = _forecastLogic.GetUserBranchID(User);
			weeklyForecastViewModel.Week = curWeek;
			weeklyForecastViewModel.Year = curYear;
			weeklyForecastViewModel.PopulateCopy(week, year);
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}
	}
}
