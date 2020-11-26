using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class OlderMinorMax40HoursAverageOver4Weeks : IWorkingCondition
	{
		public const int WEEK_SPAN = 4;
		public const int HOURS_PER_WEEK_SPAN = 40;

		private readonly GLLHelper _gllHelper = new GLLHelper();
		private readonly CalendarLogic _calendar = new CalendarLogic();

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsOlderMinor(shift.Employee))
			{
				return null;
			}

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftWorked> recentShifts = ctx.ShiftsWorked
					.Where(s =>
						s.EmployeeId == shift.EmployeeId &&
						s.IsApproved &&
						DateTime.Today.Subtract(s.Begin).Days <= WEEK_SPAN * 7)
					.ToList();

				if (recentShifts == null || recentShifts.Count == 0)
				{
					return null;
				}

				double averageRecentHours = recentShifts.Sum(s => s.End.Subtract(s.Begin).TotalHours) / WEEK_SPAN;
				if (averageRecentHours < HOURS_PER_WEEK_SPAN)
				{
					return new WorkingConditionBreach()
					{
						Message = $"Werknemer heeft gemiddeld {averageRecentHours} uur meer gewerkt over de laatste {WEEK_SPAN} weken dan de maximaal toegestane {HOURS_PER_WEEK_SPAN} uur!"
					};
				}
			}

			return null;
		}
	}
}
