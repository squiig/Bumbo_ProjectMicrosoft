using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Bumbo.BusinessLogic
{
	class ForecastLogic
	{
		private readonly ApplicationDbContext context;

		public ForecastLogic(ApplicationDbContext context)
		{
			this.context = context;
		}
		public float CalculateHours(string departmentName, int? branchId, int amount)
		{
			Branch branch = null;

			if (branchId.HasValue)
			{
				branch = context.Branches.Find(branchId);
			}

			float hoursNeeded = 0;
			if (departmentName == null)
			{
				throw new ArgumentNullException();
			}
			departmentName.ToLower();
			if (departmentName.Equals("vakkenvullen"))
			{
				float minutes = 0;
				float tempMin = context.Norms.Where(n => n.Branch.Equals(branch) && n.Task.Equals("Spiegelen")).Select(n => n.Minutes).FirstOrDefault().Value;
				minutes += tempMin * branch.ShelfMeters.Value;
				tempMin = context.Norms.Where(n => n.Branch.Equals(branch) && n.Task.Equals("Vakken vullen") || n.Task.Equals("Coli uitladen")).Sum(n => n.Minutes).Value;
				minutes += tempMin * amount;
				hoursNeeded += minutes / 60;
			}
			else if (departmentName.Equals("kassa"))
			{
				hoursNeeded += amount / context.Norms.Where(n => n.Branch.Equals(branch) && n.Task.Equals("Kassa")).Select(n => n.Amount).FirstOrDefault().Value;
			}
			else if (departmentName.Equals("vers"))
			{
				hoursNeeded += amount / context.Norms.Where(n => n.Branch.Equals(branch) && n.Task.Equals("Vers")).Select(n => n.Amount).FirstOrDefault().Value;
			}

			return hoursNeeded;
		}

		public int CalculateEmployees(float hours)
		{
			int employeesNeeded = 0;
			employeesNeeded += (int)Math.Ceiling(hours / 8);
			return employeesNeeded;
		}

		public Forecast AddForecast(int? branchId, DateTime date, string departmentName, int amount, float hours)
		{
			Forecast newForecast;


			Branch branch = null;
			Department department = null;
			if (branchId.HasValue)
			{
				branch = context.Branches.Find(branchId);
			}
			if (departmentName != null)
			{
				department = context.Departments.Find(departmentName);
			}
			newForecast = new Forecast
			{
				BranchId = branchId.Value,
				Date = date.Date,
				DepartmentName = departmentName,
				EstimatedHours = hours,
				Branch = branch,
				Department = department
			};
			departmentName = departmentName.ToLower();
			if (departmentName.Equals("vakkenvullen"))
			{
				newForecast.ColiExpected = amount;
			}
			else if (departmentName.Equals("vers") || departmentName.Equals("kassa"))
			{
				newForecast.CustomersExpected = amount;
			}
			context.Forecasts.Add(newForecast);
			context.SaveChanges();


			return newForecast;
		}

		public Forecast GetForecast(int branchId, DateTime date, string departmentName)
		{
			Forecast forecast;
			date = date.Date;
			forecast = context.Forecasts.Find(branchId, date, departmentName);
			return forecast;
		}

		public List<Forecast> GetForecastByBranch(int branchId)
		{
			List<Forecast> forecasts;
			forecasts = context.Forecasts.Where(n => n.BranchId == branchId).ToList();
			return forecasts;
		}
		public List<Forecast> GetForecastByBranchAndDate(int branchId, DateTime date)
		{
			List<Forecast> forecasts;
			date = date.Date;
			forecasts = context.Forecasts.Where(n => n.BranchId == branchId && n.Date == date).ToList();
			return forecasts;
		}
		public List<Forecast> GetForecastByBranchAndDepartment(int branchId, string departmentName)
		{
			List<Forecast> forecasts;
			forecasts = context.Forecasts.Where(n => n.BranchId == branchId && n.DepartmentName.Equals(departmentName)).ToList();
			return forecasts;
		}
	}
}
