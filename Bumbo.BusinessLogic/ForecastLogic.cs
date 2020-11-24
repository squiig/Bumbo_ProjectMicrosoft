using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Bumbo.BusinessLogic
{
	public class ForecastLogic
	{
		private readonly ForecastDataAccess _forecastDataAccess;

		public ForecastLogic()
		{
			_forecastDataAccess = new ForecastDataAccess();
		}
		public float CalculateHours(string departmentName, int? branchId, int amount)
		{
			return _forecastDataAccess.CalculateHours(departmentName, branchId, amount);
		}

		public int CalculateEmployees(float hours)
		{
			int employeesNeeded = 0;
			employeesNeeded += (int)Math.Ceiling(hours / 8);
			return employeesNeeded;
		}

		public Forecast AddForecast(int? branchId, DateTime date, string departmentName, int customerAmount,int coliAmount, float hours)
		{
			return _forecastDataAccess.AddForecast(branchId, date, departmentName, customerAmount, coliAmount, hours);
		}

		public Forecast GetForecast(int branchId, DateTime date, string departmentName)
		{
			return _forecastDataAccess.GetForecast(branchId, date, departmentName);
		}

		public List<Forecast> GetForecastByBranch(int branchId)
		{
			return _forecastDataAccess.GetForecastByBranch(branchId);
		}
		public List<Forecast> GetForecastByBranchAndDate(int branchId, DateTime date)
		{
			return _forecastDataAccess.GetForecastByBranchAndDate(branchId, date);
		}
		public List<Forecast> GetForecastByBranchAndDepartment(int branchId, string departmentName)
		{
			return _forecastDataAccess.GetForecastByBranchAndDepartment(branchId, departmentName);
		}

		public (List<List<string>>, List<List<DateTime>>) GetNormsAndOpeningHours(int branchId)
		{
			List<Norm> normList;
			List<OpeningHours> openingHoursList;
			(normList, openingHoursList) = _forecastDataAccess.GetNormsAndOpeningHours(branchId);
			List<List<string>> norms = new List<List<string>>();
			foreach(Norm n in normList)
			{
				norms.Add(new List<string> { n.Task, n.Description });
			}
			List<List<DateTime>> openingHours = new List<List<DateTime>>();
			foreach (OpeningHours n in openingHoursList)
			{
				if (n.TimeClosed.HasValue)
				{
					openingHours.Add(new List<DateTime> { n.TimeOpen, n.TimeClosed.Value });
				}
				else
				{
					openingHours.Add(new List<DateTime> { n.TimeOpen, new DateTime() });
				}
			}
			return (norms, openingHours);
		}
	}
}
