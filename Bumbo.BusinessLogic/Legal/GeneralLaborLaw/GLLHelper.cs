using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw
{
	/*
	 * When possible, this class should use decimal for floating points
	 * instead of float or double because we're talking about money,
	 * which generally requires max precision.
	 */
	class GLLHelper
	{
		public const int YOUNGER_MINOR_LIMIT = 16;
		public const int YOUNGER_MINOR_MAX_SHIFT_HOUR = 19; // 7:00 pm
		public const int YOUNGER_MINOR_MAX_DAYS_PER_WEEK = 5;
		public const int OLDER_MINOR_LIMIT = 18;
		public const int OLDER_MINOR_MAX_AVERAGE_HOURS_WEEK_SPAN = 4;
		public const int OLDER_MINOR_MAX_AVERAGE_HOURS_PER_WEEK_SPAN = 40;
		public const int ADULT_AGE = 18;
		public const int MAX_HOURS_PER_WEEK = 60;
		public const int MINUTES_UNTIL_FIRST_BREAK = 270; // 4.5 hours
		public const int MINUTES_UNTIL_SECOND_BREAK = 480; // 8 hours
		public const decimal NORMAL_SICK_PAYOUT_PERCENTAGE = 0.7m;

		private readonly CalendarLogic _calendar = new CalendarLogic();

		public decimal GetNormalizedShiftPayoutPercentage(IShift shift)
		{
			// look in historical employee data to check which hours were sick hours and perform calculation etc.

			// factor in all allowance rules

			return 1m;
		}

		public double GetTotalPayoutHours(IShift shift)
		{
			//TODO: pauzes er vanaf halen
			return shift.End.Subtract(shift.Begin).TotalHours;
		}

		#region Age Checks
		public bool IsYoungerMinor(Employee employee)
		{
			return _calendar.GetAgeInYears(employee.Birthdate) < YOUNGER_MINOR_LIMIT;
		}

		public bool IsOlderMinor(Employee employee)
		{
			int age = _calendar.GetAgeInYears(employee.Birthdate);
			return age >= YOUNGER_MINOR_LIMIT && age < OLDER_MINOR_LIMIT;
		}

		public bool IsAdult(Employee employee)
		{
			return _calendar.GetAgeInYears(employee.Birthdate) >= ADULT_AGE;
		}
		#endregion
	}
}
