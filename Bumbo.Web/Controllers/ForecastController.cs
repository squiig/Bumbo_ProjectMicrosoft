using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.Web.ViewModels.Forecast;
using Bumbo.Web.ViewModels;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Bumbo.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Bumbo.DataAccess.Helpers;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;
using Roles = Bumbo.BusinessLogic.Helpers.Roles;

namespace Bumbo.Web.Controllers
{
	[Authorize]
	public class ForecastController : Controller
	{
		private readonly ForecastLogic _forecastLogic;
		private readonly CalendarLogic _calendarLogic;
		private readonly UserManager<IdentityUser> _userManager;
		private DateTime _lookupDate;
		private bool _isSaving;
		private int _branchId;

		public ForecastController(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_forecastLogic = new ForecastLogic(_userManager);
			_calendarLogic = new CalendarLogic();
			_lookupDate = DateTime.Now;
			_isSaving = false;
		}

		// GET: ForecastController
		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult Index()
		{
			return View();
		}

		// GET: ForecastController/Details/5
		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult Details(int id)
		{
			return View();
		}

		// GET: ForecastController/Create
		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult Create()
		{
			return View();
		}

		// POST: ForecastController/Create
		[Authorize(Roles = Roles.MANAGER)]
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
		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult Edit(int id)
		{
			_branchId = _forecastLogic.GetUserBranchID(User);
			WeeklyForecastViewModel temp = new WeeklyForecastViewModel
			{
				Week = _calendarLogic.GetIso8601WeekOfYear(_lookupDate),
				Year = _lookupDate.Year,
				BranchId = _branchId
			};
			temp.Populate();
			temp.SetNormsAndOpeningHours();
			return View(temp);
		}

		// POST: ForecastController/Edit/5
		[Authorize(Roles = Roles.MANAGER)]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				_isSaving = false;
				_branchId = _forecastLogic.GetUserBranchID(User);
				weeklyForecastViewModel.UpdateForecasts(_branchId, _isSaving);
				weeklyForecastViewModel.SetNormsAndOpeningHours();
				ModelState.Clear();
				return View(weeklyForecastViewModel);
			}
			catch
			{
				//return View(new RequestErrorViewModel());
				return View();
			}
		}

		// GET: ForecastController/Delete/5
		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: ForecastController/Delete/5
		[Authorize(Roles = Roles.MANAGER)]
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

		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult Save(int id, WeeklyForecastViewModel weeklyForecastViewModel)
		{
			try
			{
				ModelState.Clear();
				_isSaving = true;
				_branchId = _forecastLogic.GetUserBranchID(User);
				weeklyForecastViewModel.UpdateForecasts(_branchId, _isSaving);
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
				return View(new RequestErrorViewModel());
			}
		}

		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult NextWeek(WeeklyForecastViewModel weeklyForecastViewModel)
		{
			_lookupDate = _calendarLogic.GetFirstDayOfWeek(weeklyForecastViewModel.Week, weeklyForecastViewModel.Year).AddDays(7);
			weeklyForecastViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(_lookupDate);
			weeklyForecastViewModel.Year = _lookupDate.Year;
			weeklyForecastViewModel.Populate();
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}

		[Authorize(Roles = Roles.MANAGER)]
		public ActionResult PreviousWeek(WeeklyForecastViewModel weeklyForecastViewModel)
		{
			_lookupDate = _calendarLogic.GetFirstDayOfWeek(weeklyForecastViewModel.Week, weeklyForecastViewModel.Year).AddDays(-7);
			weeklyForecastViewModel.Week = _calendarLogic.GetIso8601WeekOfYear(_lookupDate);
			weeklyForecastViewModel.Year = _lookupDate.Year;
			weeklyForecastViewModel.Populate();
			weeklyForecastViewModel.SetNormsAndOpeningHours();
			ModelState.Clear();
			return View("Edit", weeklyForecastViewModel);
		}

		[Authorize(Roles = Roles.MANAGER)]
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
