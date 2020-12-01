using Bumbo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Bumbo.DataAccess
{
	public class ForecastDataAccess
	{

		public Forecast AddForecast(int? branchId, DateTime date, string departmentName, int customerAmount, int coliAmount, float hours)
		{
			Forecast newForecast;


			Branch branch = null;
			Department department = null;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				if (branchId.HasValue)
				{
					branch = context.Branches.Find(branchId);
				}
				if (departmentName != null)
				{
					department = context.Departments.Find(departmentName);
				}
				if (GetForecast(branchId.Value, date.Date, departmentName) != null)
				{
					newForecast = context.Forecasts.Find(branchId.Value, date.Date, departmentName);
					newForecast.EstimatedHours = hours;
					newForecast.ColiExpected = coliAmount;
					newForecast.CustomersExpected = customerAmount;
				}
				else
				{
					newForecast = new Forecast()
					{
						BranchId = branchId.Value,
						Date = date.Date,
						DepartmentName = departmentName,
						EstimatedHours = hours,
						Branch = branch,
						Department = department,
						ColiExpected = coliAmount,
						CustomersExpected = customerAmount
					};
					context.Forecasts.Add(newForecast);
				}
				context.SaveChanges();
			}


			return newForecast;
		}

		public Forecast GetForecast(int branchId, DateTime date, string departmentName)
		{
			Forecast forecast;
			date = date.Date;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				forecast = context.Forecasts.Find(branchId, date, departmentName);
			}
			return forecast;
		}

		public List<Forecast> GetForecastByBranch(int branchId)
		{
			List<Forecast> forecasts;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				forecasts = context.Forecasts.Where(n => n.BranchId == branchId).ToList();
			}
			return forecasts;
		}
		public List<Forecast> GetForecastByBranchAndDate(int branchId, DateTime date)
		{
			List<Forecast> forecasts;
			date = date.Date;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				forecasts = context.Forecasts.Where(n => n.BranchId == branchId && n.Date == date).ToList();
			}
			return forecasts;
		}
		public List<Forecast> GetForecastByBranchAndDepartment(int branchId, string departmentName)
		{
			List<Forecast> forecasts;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				forecasts = context.Forecasts.Where(n => n.BranchId == branchId && n.DepartmentName.Equals(departmentName)).ToList();
			}
			return forecasts;
		}

		public List<DateTime> GetPastForecastWeeks(int branchID, DateTime curWeek)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				List<DateTime> weeks = context.Forecasts.Where(f => f.Date < curWeek).Select(f => f.Date).OrderBy(f => f).ToList();
				return weeks;
			}
		}
	}
}
