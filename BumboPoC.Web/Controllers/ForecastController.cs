using System;
using System.Collections.Generic;
using System.Linq;
using BumboPoC.Web.Data;
using BumboPoC.Web.Data.Models;
using BumboPoC.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BumboPoC.Web.Controllers
{
	public class ForecastController : Controller
	{
		//private DateTime GetDateByDayOfWeekInYear(int dayOfWeek, int week)
		//{
		//	var jan1 = new DateTime(DateTime.Today.Year, 1, 1);
		//	var startOfFirstWeek = jan1.AddDays(1 - (int)(jan1.DayOfWeek));
		//	var weeks =
		//		Enumerable
		//			.Range(0, 54)
		//			.Select(i => new {
		//				weekStart = startOfFirstWeek.AddDays(i * 7)
		//			})
		//			.TakeWhile(x => x.weekStart.Year <= jan1.Year)
		//			.Select(x => new {
		//				x.weekStart,
		//				weekFinish = x.weekStart.AddDays(4)
		//			})
		//			.SkipWhile(x => x.weekFinish < jan1.AddDays(1))
		//			.Select((x, i) => new {
		//				x.weekStart,
		//				x.weekFinish,
		//				weekNum = i + 1
		//			});
		//	return weeks.First(w => w.weekNum == week).weekStart.AddDays(dayOfWeek);
		//}

		[HttpGet]
		public IActionResult Edit()
		{
			ForecastViewModel viewModel = new ForecastViewModel()
			{
				Date = DateTime.Today,
				BranchId = 1
			};

			using (var db = new ContextFactory().CreateDbContext(null))
			{
				if (db.Forecasts.Any())
				{
					Forecasts fc = db.Forecasts.First();
					viewModel.Date = fc.Date;
					viewModel.BranchId = fc.BranchesId;
					viewModel.ColiExpected = fc.ColiExpected;
					viewModel.CustomersExpected = fc.CustomersExpected;
					viewModel.EstimatedHoursKassa = fc.EstimatedHours_Kassa;
					viewModel.EstimatedHoursVakkenvullen = fc.EstimatedHours_Vakkenvullen;
					viewModel.EstimatedHoursVers = fc.EstimatedHours_Vers;
				}
			}

			return View(viewModel);
		}

		private float CalculateKassaHours(ForecastViewModel viewModel, List<Norms> norms)
		{
			var norm = norms.FirstOrDefault(n => n.Task.Equals("Kassa"));
			if (viewModel.CustomersExpected < 0)
				return 0f; // actually false data
			return (float)norm.HoursOfWorkOnDepartment(viewModel.CustomersExpected);
		}

		private float CalculateVakkenvullenHours(ForecastViewModel viewModel, List<Norms> norms)
		{
			var stockingNorm = norms.FirstOrDefault(n => n.Task.Equals("Vakken vullen"));
			var coliUnloadingNorm = norms.FirstOrDefault(n => n.Task.Equals("Coli uitladen"));
			var mirrorNorm = norms.FirstOrDefault(n => n.Task.Equals("Spiegelen"));
			int coli = viewModel.ColiExpected;
			int meters = 200;
			if (viewModel.ColiExpected < 0)
				return 0f; // actually false data
			return (float) (stockingNorm.StockingShelvesHoursOfWork(coli)
			                + coliUnloadingNorm.Amount * coli
			                + mirrorNorm.Mirroring(meters));
		}

		private float CalculateVersHours(ForecastViewModel viewModel, List<Norms> norms)
		{
			var norm = norms.FirstOrDefault(n => n.Task.Equals("Vers"));
			if (viewModel.CustomersExpected < 0)
				return 0f; // actually false data
			return (float) norm.HoursOfWorkOnDepartment(viewModel.CustomersExpected);
		}

		[HttpPost]
		public IActionResult Edit(ForecastViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				using (var db = new ContextFactory().CreateDbContext(null))
				{
					var norms = db.Norms.ToList();
					var branchId = viewModel.BranchId;
					var existingForecast = db.Set<Forecasts>().Find(branchId, DateTime.Today);
					if (existingForecast == null)
					{
						db.Forecasts.Add(new Forecasts()
						{
							Date = viewModel.Date,
							BranchesId = branchId,
							ColiExpected = viewModel.ColiExpected,
							CustomersExpected = viewModel.CustomersExpected,
							EstimatedHours_Kassa = CalculateKassaHours(viewModel, norms),
							EstimatedHours_Vakkenvullen = CalculateVakkenvullenHours(viewModel, norms),
							EstimatedHours_Vers = CalculateVersHours(viewModel, norms)
						});
					}
					else
					{
						// update (WERKT NOG NIET for some reason)
						existingForecast.ColiExpected = viewModel.ColiExpected;
						existingForecast.CustomersExpected = viewModel.CustomersExpected;
						existingForecast.EstimatedHours_Kassa = CalculateKassaHours(viewModel, norms);
						existingForecast.EstimatedHours_Vakkenvullen = CalculateVakkenvullenHours(viewModel, norms);
						existingForecast.EstimatedHours_Vers = CalculateVersHours(viewModel, norms);
					}

					db.SaveChanges();
				}
			}

			return RedirectToAction(nameof(Edit));
		}
	}
}
