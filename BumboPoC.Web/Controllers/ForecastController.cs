using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BumboPoC.Web.Data;
using BumboPoC.Web.Data.Models;
using BumboPoC.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BumboPoC.Web.Controllers
{
	public class ForecastController : Controller
	{
		private DateTime GetDateByDayOfWeekInYear(int dayOfWeek, int week)
		{
			var jan1 = new DateTime(DateTime.Today.Year, 1, 1);
			var startOfFirstWeek = jan1.AddDays(1 - (int)(jan1.DayOfWeek));
			var weeks =
				Enumerable
					.Range(0, 54)
					.Select(i => new {
						weekStart = startOfFirstWeek.AddDays(i * 7)
					})
					.TakeWhile(x => x.weekStart.Year <= jan1.Year)
					.Select(x => new {
						x.weekStart,
						weekFinish = x.weekStart.AddDays(4)
					})
					.SkipWhile(x => x.weekFinish < jan1.AddDays(1))
					.Select((x, i) => new {
						x.weekStart,
						x.weekFinish,
						weekNum = i + 1
					});
			return weeks.Where(w => w.weekNum == week).First().weekStart.AddDays(dayOfWeek);
		}

		[HttpGet]
		public IActionResult Edit()
		{
			List<ForecastViewModel> forecasts = new List<ForecastViewModel>();

			using (var db = new ContextFactory().CreateDbContext(null))
			{
				//forecastEditViewModel.DepartmentNames = db.Departments.Select(d => d.Name).ToList();

				for (int i = 0; i < 7; i++)
				{
					var date = GetDateByDayOfWeekInYear(i, 1);
					if (db.Forecasts.Any(f => f.Date.Equals(date)))
					{
						foreach (var fc in db.Forecasts.Where(f => f.Date.Equals(date)))
						{
							forecasts.Add(new ForecastViewModel()
							{
								Date = fc.Date,
								Coli_Expected = fc.Coli_Expected ?? -1,
								Customers_Expected = fc.Customers_Expected ?? -1,
								Hours_Needed = fc.Hours_Needed,
								DepartmentName = fc.DepartmentName
							});
						}
					}
					else
					{
						foreach (string departmentName in db.Departments.Select(d => d.Name).ToList())
						{
							forecasts.Add(new ForecastViewModel()
							{
								Date = date,
								DepartmentName = departmentName
							});
						}
					}
				}
			}

			return View(forecasts);
		}

		private double GetHoursNeeded(ForecastViewModel forecast, Branches branch, List<Norms> norms)
		{
			Norms norm1;
			switch (forecast.DepartmentName)
			{
				case "vers":
					norm1 = norms.Where(n => n.Task.Equals("Vers")).FirstOrDefault();
					if (forecast.Customers_Expected < 0)
						return 0f;
					return norm1.HoursOfWorkOnDepartment(forecast.Customers_Expected);
				case "vakkenvullen":
					norm1 = norms.Where(n => n.Task.Equals("Vakken vullen")).FirstOrDefault();
					var norm2 = norms.Where(n => n.Task.Equals("Coli uitladen")).FirstOrDefault();
					var norm3 = norms.Where(n => n.Task.Equals("Spiegelen")).FirstOrDefault();
					if (forecast.Coli_Expected < 0)
						return 0f;
					return norm1.StockingShelvesHoursOfWork(forecast.Coli_Expected) + (double)(norm2.Amount * forecast.Coli_Expected) + (branch.ShelfMeters.HasValue ? norm3.Mirroring(branch.ShelfMeters.Value) : 0);
				case "kassa":
					norm1 = norms.Where(n => n.Task.Equals("Kassa")).FirstOrDefault();
					if (forecast.Customers_Expected < 0)
						return 0f;
					return norm1.HoursOfWorkOnDepartment(forecast.Customers_Expected);
				default:
					return -1;
			}
		}

		[HttpPost]
		public IActionResult Edit(List<ForecastViewModel> viewModels)
		{
			if (ModelState.IsValid)
			{
				using (var db = new ContextFactory().CreateDbContext(null))
				{
					var norms = db.Norms.ToList();
					foreach (var forecast in viewModels)
					{
						db.Forecasts.Add(new Forecasts()
						{
							Date = forecast.Date,
							DepartmentName = forecast.DepartmentName,
							Coli_Expected = forecast.Coli_Expected,
							Customers_Expected = forecast.Customers_Expected,
							Hours_Needed = (float)GetHoursNeeded(forecast, db.Branches.FirstOrDefault(), norms)
						});
					}

					db.SaveChanges();
				}
			}

			return RedirectToAction("Edit");
		}
	}
}
