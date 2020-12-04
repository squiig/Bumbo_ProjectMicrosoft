using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class YoungerMinorMax5DaysPerWeek : IWorkingCondition
	{
		public const int YOUNGER_MINOR_MAX_DAYS_PER_WEEK = 5;

		private readonly GLLHelper _gllHelper = new GLLHelper();
		private readonly CalendarLogic _calendar = new CalendarLogic();

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsYoungerMinor(shift.Employee))
			{
				return null;
			}

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftPlanned> shiftsThisWeek = ctx.ShiftsPlanned
					.Where(s => s.EmployeeId == shift.EmployeeId
					            && s.IsPublished
					            && _calendar.GetIso8601WeekOfYear(s.Begin) == _calendar.GetIso8601WeekOfYear(shift.Begin))
					.ToList();

				if (shiftsThisWeek == null || shiftsThisWeek.Count == 0)
				{
					return null;
				}

				int distinctDayCount = shiftsThisWeek.Select(s => s.Begin.Date).Distinct().Count();
				if (distinctDayCount > YOUNGER_MINOR_MAX_DAYS_PER_WEEK)
				{
					return new WorkingConditionBreach()
					{
						Message = $"Werknemer werkt meer dan het toegestane maximum van {YOUNGER_MINOR_MAX_DAYS_PER_WEEK} dagen deze week!"
					};
				}
			}

			return null;
		}
	}
}
