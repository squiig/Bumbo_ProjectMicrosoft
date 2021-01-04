using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
	public class WorkedHoursLogic
	{
		private readonly WorkedHoursDataAccess _workedHoursDataAccess;
		private readonly EmployeeDataAccess _employeeDataAccess;


		public WorkedHoursLogic()
		{
			_employeeDataAccess = new EmployeeDataAccess();
			_workedHoursDataAccess = new WorkedHoursDataAccess();
		}

		public List<ShiftWorked> GetShiftsWorked(IdentityUser user)
		{
			Employee employee = _employeeDataAccess.GetEmployeeByUserId(user.Id);

			return _workedHoursDataAccess.GetShiftsWorkedToCheck(employee.BranchId);
		}

		public List<string> GetWeeksAndYear(List<ShiftWorked> shiftPlanned)
		{
			List<string> weeks = new List<string>();
			foreach (ShiftWorked time in shiftPlanned)
			{
				DayOfWeek dayOfWeek = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time.Begin);
				DateTime tempTime = time.Begin;
				int year = time.Begin.Year;
				if (dayOfWeek >= DayOfWeek.Monday && dayOfWeek <= DayOfWeek.Wednesday)
				{
					tempTime = tempTime.AddDays(3);
				}

				int weekNumber = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(tempTime,
					CalendarWeekRule.FirstFourDayWeek,
					DayOfWeek.Monday);

				StringBuilder temp = new StringBuilder(weekNumber.ToString() + year.ToString(), 6);


				if (temp.Length == 5)
				{
					temp.Insert(0, "0");
				}

				if (!weeks.Contains(temp.ToString()))
				{
					weeks.Add(temp.ToString());
				}
			}

			//https://stackoverflow.com/questions/11154673/get-the-correct-week-number-of-a-given-date
			return weeks;
		}

		public List<ShiftWorked> GetShiftsWorkedForDay(in DateTime currentDay)
		{
			return _workedHoursDataAccess.GetShiftsWorkedForDay(currentDay);
		}

	}
}
