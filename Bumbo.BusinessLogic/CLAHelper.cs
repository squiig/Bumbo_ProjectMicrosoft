using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
	/*
	 * When possible, this class should use decimal for floating points
	 * instead of float or double because we're talking about money,
	 * which generally requires max precision.
	 */
	public class CLAHelper
	{
		public const int YOUNGER_MINOR_LIMIT = 16;
		public const int YOUNGER_MINOR_MAX_SHIFT_HOUR = 19; // 7:00 pm
		public const int YOUNGER_MINOR_MAX_HOURS = 8;
		public const int OLDER_MINOR_LIMIT = 18;
		public const int OLDER_MINOR_MAX_HOURS = 9;
		public const int OLDER_MINOR_MAX_AVERAGE_HOURS_PER_4_WEEKS = 40;
		public const int ADULT_AGE = 18;
		public const int ADULT_MAX_HOURS = 12;
		public const int MAX_HOURS_PER_WEEK = 60;
		public const int MINUTES_UNTIL_FIRST_BREAK = 270; // 4.5 hours
		public const int MINUTES_UNTIL_SECOND_BREAK = 480; // 8 hours
		public const decimal NORMAL_SICK_PAYOUT_PERCENTAGE = 0.7m;

		private readonly CalendarLogic _calendar = new CalendarLogic();

		public bool IsShiftLegal(IShift shift)
		{
			int week = _calendar.GetIso8601WeekOfYear(shift.Begin);
			return
				ShiftHasEnoughBreaks(shift) &&
				IsShiftLengthAllowed(shift) &&
				IsShiftTimesAllowed(shift) &&
				HasLegalWorkweek(shift.Employee, week) &&
				HasLegalAverageHoursSoFar(shift) &&
				HasAllowedWeeklyHourAmount(shift.Employee, week);
		}

		public double GetHoursPaid(IShift shift)
		{
			return shift.End.Subtract(shift.Begin).TotalHours;
		}

		public decimal GetNormalizedShiftPayoutPercentage(IShift shift)
		{
			// look in historical employee data to check which hours were sick hours and perform calculation etc.

			// factor in all allowance rules

			return 1m;
		}

		public bool HasLegalWorkweek(Employee employee, int week)
		{
			if (IsYoungerMinor(employee))
			{
				// inner join employee with shifts that week and check if the sum of days are below the max days per week

				// then also check if this is a school week, and if the total sum of hours that week are below the max allowed for school weeks
			}

			return true;
		}

		public bool HasLegalAverageHoursSoFar(IShift shift)
		{
			if (IsOlderMinor(shift.Employee))
			{
				// inner join employee with shifts over the past 4 weeks and check if the average hours are below the max allowed
			}

			return true;
		}

		public bool ShiftHasEnoughBreaks(IShift shift)
		{
			if (shift.End.Subtract(shift.Begin).Minutes > MINUTES_UNTIL_FIRST_BREAK)
			{
				// return false if there is no first break planned...?

				if (shift.End.Subtract(shift.Begin).Minutes > MINUTES_UNTIL_SECOND_BREAK)
				{
					// return false if there is no second break planned...?
				}
			}

			return true;
		}

		public bool IsShiftLengthAllowed(IShift shift)
		{
			if (IsYoungerMinor(shift.Employee))
			{
				// TODO: Include school hours
				return shift.End.Subtract(shift.Begin).Hours <= YOUNGER_MINOR_MAX_HOURS;
			}

			if (IsOlderMinor(shift.Employee))
			{
				// TODO: Include school hours
				return shift.End.Subtract(shift.Begin).Hours <= OLDER_MINOR_MAX_HOURS;
			}

			return shift.End.Subtract(shift.Begin).Hours <= ADULT_MAX_HOURS;
		}

		public bool IsShiftTimesAllowed(IShift shift)
		{
			if (IsYoungerMinor(shift.Employee) && shift.End.TimeOfDay.TotalHours > YOUNGER_MINOR_MAX_SHIFT_HOUR)
			{
				return false;
			}

			return true;
		}

		private bool HasAllowedWeeklyHourAmount(Employee employee, int week)
		{
			// inner join employee with shifts that week and check if the sum of hours are below the max hours per week

			return false;
		}

		#region Age Checks
		private bool IsYoungerMinor(Employee employee)
		{
			return _calendar.GetAgeInYears(employee.Birthdate) < YOUNGER_MINOR_LIMIT;
		}

		private bool IsOlderMinor(Employee employee)
		{
			int age = _calendar.GetAgeInYears(employee.Birthdate);
			return age >= YOUNGER_MINOR_LIMIT && age < OLDER_MINOR_LIMIT;
		}

		private bool IsAdult(Employee employee)
		{
			return _calendar.GetAgeInYears(employee.Birthdate) >= ADULT_AGE;
		}
		#endregion
	}
}
