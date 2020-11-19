using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
	public class CLAHelper
	{
		private const int MINUTES_UNTIL_FIRST_BREAK = 270; // 4.5 hours
		private const int MINUTES_UNTIL_SECOND_BREAK = 480; // 8 hours
		private const int MAX_HOURS_PER_SHIFT = 12;
		private const int MAX_HOURS_PER_WEEK = 60;
		private const float NORMAL_SICK_PAYOUT_PERCENTAGE = 0.7f;

		public bool ShiftHasEnoughBreaks(ShiftPlanned shift)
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

		public bool IsShiftLengthAllowed(ShiftPlanned shift)
		{
			return shift.End.Subtract(shift.Begin).Hours <= MAX_HOURS_PER_SHIFT;
		}

		public bool HasAllowedWeeklyHourAmount(Employee employee, int week)
		{
			// inner join employee with shifts that week and check if the sum of hours are below the max hours per week

			return false;
		}

		public float GetNormalizedShiftPayoutPercentage(ShiftWorked shift)
		{
			// look in historical employee data to check which hours were sick hours and perform calculation etc.

			return 1f;
		}
	}
}
