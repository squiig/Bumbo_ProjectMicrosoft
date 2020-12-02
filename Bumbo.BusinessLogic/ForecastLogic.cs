using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.BusinessLogic
{
	public class ForecastLogic
	{
		private readonly ForecastDataAccess _forecastDataAccess;
		private UserManager<IdentityUser> _userManager;
		private NormLogic _normLogic;

		public ForecastLogic(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_forecastDataAccess = new ForecastDataAccess();
			_normLogic = new NormLogic();
		}
		public ForecastLogic()
		{
			_forecastDataAccess = new ForecastDataAccess();
			_normLogic = new NormLogic();
		}

		public float CalculateHours(string departmentName, int? branchId, int amount)
		{
			Branch branch = null;
			float hoursNeeded = 0;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				if (branchId.HasValue)
				{
					branch = context.Branches.Find(branchId);
				}

				if (departmentName == null)
				{
					throw new ArgumentNullException();
				}
				departmentName.ToLower();
				if (departmentName.Equals("vakkenvullen"))
				{
					float minutes = 0;
					float tempMin = _normLogic.GetNormByBranchAndTask(branchId ?? 1, "Spiegelen").Minutes.Value;
					minutes += tempMin * branch.ShelfMeters.Value;
					tempMin = _normLogic.GetNormByBranchAndTask(branchId ?? 1, "Vakken vullen").Minutes.Value;
					tempMin += _normLogic.GetNormByBranchAndTask(branchId ?? 1, "Coli uitladen").Minutes.Value;
					minutes += tempMin * amount;
					hoursNeeded += minutes / 60;
				}
				else if (departmentName.Equals("kassa"))
				{
					hoursNeeded += (float)amount / _normLogic.GetNormByBranchAndTask(branchId ?? 1, "Kassa").Amount.Value;
				}
				else if (departmentName.Equals("vers"))
				{
					hoursNeeded += (float)amount / _normLogic.GetNormByBranchAndTask(branchId ?? 1, "Vers").Amount.Value;
				}
			}

			return hoursNeeded;
		}

		public int CalculateEmployees(float hours)
		{
			int employeesNeeded = 0;
			employeesNeeded += (int)Math.Ceiling(hours / 8);
			return employeesNeeded;
		}

		public Forecast AddForecast(int? branchId, DateTime date, string departmentName, int customerAmount, int coliAmount, float hours)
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

		public (List<Norm>, List<OpeningHours>) GetNormsAndOpeningHoursDB(int branchId)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				List<Norm> normList = _normLogic.GetAllBranchNorms(branchId);
				List<OpeningHours> openingHoursList = context.OpeningHours.Where(n => n.BranchId == branchId).OrderBy(n => n.TimeOpen).ToList();
				return (normList, openingHoursList);
			}
		}

		public (List<List<string>>, List<List<DateTime>>) GetNormsAndOpeningHours(int branchId)
		{
			List<Norm> normList;
			List<OpeningHours> openingHoursList;
			(normList, openingHoursList) = GetNormsAndOpeningHoursDB(branchId);
			List<List<string>> norms = new List<List<string>>();
			foreach (Norm n in normList)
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

		public int GetUserBranchID(ClaimsPrincipal currentUser)
		{
			EmployeeQueries queries = new EmployeeQueries();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				string userId = _userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id;
				//return queries.GetByUserIdWithBranch(userId, context).Branch.Id;
				return context.Employees.Where(e => e.UserId == userId).FirstOrDefault().BranchId;
			}
		}

		public List<DateTime> GetPastForecastWeeks(int branchID, DateTime curWeek)
		{
			CalendarLogic calendarLogic = new CalendarLogic();
			List<DateTime> weeks = _forecastDataAccess.GetPastForecastWeeks(branchID, curWeek);
			int week = 0;
			int year = 0;
			for (int i = 0; i < weeks.Count; i++)
			{
				int checkWeek = calendarLogic.GetIso8601WeekOfYear(weeks[i]);
				int checkYear = weeks[i].Year;
				if (checkWeek == week && checkYear == year)
				{
					weeks.RemoveAt(i);
					i--;
				}else if((checkWeek > week && checkYear >= year) || (checkWeek <= week && checkYear > year))
				{
					week = checkWeek;
					year = checkYear;
				}
			}
			return weeks;
		}
	}
}
