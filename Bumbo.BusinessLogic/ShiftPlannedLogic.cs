using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
	public class ShiftPlannedLogic
	{
		private readonly ShiftPlannedDataAccess _shiftPlannedDataAccess;
		private readonly EmployeeLogic _employeeLogic;

		public ShiftPlannedLogic()
		{
			_shiftPlannedDataAccess = new ShiftPlannedDataAccess();
			_employeeLogic = new EmployeeLogic();
		}

		public List<ShiftPlanned> GetShiftPlannedFromToday(IdentityUser identityUser)
		{
			Employee employee;
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				employee = ctx.Employees.GetByUserIdWithBranch(identityUser.Id);
			}

			DateTime time = DateTime.Today;
			int minDays = 1 - (int) time.DayOfWeek;
			return _shiftPlannedDataAccess.GetShiftPlannedFromToday(time.AddDays(minDays), employee.Branch);
		}

		public List<ShiftPlanned> GetShiftsForDay(DateTime dateTime)
		{
			return _shiftPlannedDataAccess.GetShiftsForDay(dateTime);
		}

		public ShiftPlanned GetLatestShiftPlanned()
		{
			return _shiftPlannedDataAccess.GetLatestShiftPlanned();
		}

		public bool CreateShiftForNewWeek(IdentityUser identityUser)
		{
			ShiftPlanned latestShiftPlanned = GetLatestShiftPlanned();

			if (latestShiftPlanned == null)
			{
				string employeeId = _employeeLogic.GetEmployeeByUserId(identityUser.Id).Id;

				ShiftPlanned shift = new ShiftPlanned
				{
					Begin = DateTime.Today.FirstDayInWeek(),
					End = DateTime.Today.FirstDayInWeek(),
					EmployeeId = employeeId,
					DepartmentName = "vers",
					IsPublished = false
				};

				return _shiftPlannedDataAccess.CreateNewShiftForNewWeek(shift, 0);
			}

			int day = (int) latestShiftPlanned.Begin.DayOfWeek;
			int plusDays = 8 - day;
			if (day == 0)
			{
				plusDays = 1;
			}

			return _shiftPlannedDataAccess.CreateNewShiftForNewWeek(latestShiftPlanned, plusDays);
		}

		public List<string> GetWeeksAndYear(List<ShiftPlanned> shiftPlanned)
		{
			List<string> weeks = new List<string>();
			foreach (ShiftPlanned time in shiftPlanned)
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

		public DateTime GetFirstDayOfWeek(int weekNumber, int year)
		{
			DateTime jan1 = new DateTime(year, 1, 1);
			int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;

			// Use first Thursday in January to get first week of the year as
			// it will never be in Week 52/53
			DateTime firstThursday = jan1.AddDays(daysOffset);
			Calendar cal = CultureInfo.CurrentCulture.Calendar;
			int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

			int weekNum = weekNumber;
			// As we're adding days to a date in Week 1,
			// we need to subtract 1 in order to get the right date for week #1
			if (firstWeek == 1)
			{
				weekNum -= 1;
			}

			// Using the first Thursday as starting week ensures that we are starting in the right year
			// then we add number of weeks multiplied with days
			DateTime result = firstThursday.AddDays(weekNum * 7);

			// Subtract 3 days from Thursday to get Monday, which is the first weekday in ISO8601
			return result.AddDays(-3);
		}

		public bool CreateShift(ShiftPlanned shift, DateTime dateTime)
		{
			DateTime startTime =
				DateTimeHelper.CreateDateFromTime(dateTime.Year, dateTime.Month, dateTime.Day, shift.BeginTime);
			DateTime endTime =
				DateTimeHelper.CreateDateFromTime(dateTime.Year, dateTime.Month, dateTime.Day, shift.EndTime);
			ShiftPlanned dayShift = _shiftPlannedDataAccess.GetShiftsForDay(dateTime).First();
			if (dayShift.IsPublished)
			{
				shift.IsPublished = true;
			}

			shift.Begin = startTime;
			shift.End = endTime;
			shift.EmployeeId = shift.Employee.Id;
			shift.Employee = null;
			return _shiftPlannedDataAccess.CreateShiftPlanned(shift);
		}

		public bool EditShift(ShiftPlanned oldShift, DateTime newBegin, DateTime newEnd)
		{
			DateTime newBeginTime = DateTimeHelper.CreateDateFromTime(oldShift.Begin.Year, oldShift.Begin.Month,
				oldShift.Begin.Day, newBegin);
			DateTime newEndTime = DateTimeHelper.CreateDateFromTime(oldShift.Begin.Year, oldShift.Begin.Month,
				oldShift.Begin.Day, newEnd);
			return _shiftPlannedDataAccess.EditShiftPlanned(oldShift, newBeginTime, newEndTime);
		}

		public bool DeleteShift(ShiftPlanned shiftPlanned)
		{
			return _shiftPlannedDataAccess.DeleteShiftPlanned(shiftPlanned);
		}

		public bool PublishShift(in DateTime day)
		{
			for (int i = 0; i < 6; i++)
			{
				List<ShiftPlanned> shifts = this.GetShiftsForDay(day.AddDays(i));
				foreach (ShiftPlanned shift in shifts)
				{
					if (_shiftPlannedDataAccess.PublishShift(shift) == false)
					{
						return false;
					}
				}
			}

			return true;
		}
	}
}
