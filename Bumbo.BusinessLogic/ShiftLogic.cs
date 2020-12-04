using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
	public class ShiftLogic
	{
		public double GetShiftPortionOnDate(IShift shift, DateTime day)
		{
			double shiftPortionToday = 0;
			double fullShiftLength = shift.End.Subtract(shift.Begin).TotalHours;
			bool shiftBegunToday = shift.Begin.Date.Equals(day.Date);
			bool shiftEndedToday = shift.End.Date.Equals(day.Date);

			if (shiftBegunToday && shiftEndedToday)
			{
				shiftPortionToday = fullShiftLength;
			}
			else
			{
				if (shiftBegunToday)
				{
					double timeNextDay = shift.End.TimeOfDay.TotalHours;
					shiftPortionToday = fullShiftLength - timeNextDay;
				}
				else if (shiftEndedToday)
				{
					shiftPortionToday = shift.End.TimeOfDay.TotalHours;
				}
			}

			return shiftPortionToday;
		}
	}
}
