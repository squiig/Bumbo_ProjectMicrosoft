using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class Max60HoursPerWeek : IWorkingCondition
	{
		public const int MAX_HOURS_PER_WEEK = 60;

		private readonly GLLHelper _gllHelper = new GLLHelper();
		private readonly CalendarLogic _calendar = new CalendarLogic();

		public WorkingConditionBreach Validate(IShift shift)
		{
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

				double hoursThisWeek = shiftsThisWeek.Sum(s => s.End.Subtract(s.Begin).TotalHours);
				if (hoursThisWeek > MAX_HOURS_PER_WEEK)
				{
					return new WorkingConditionBreach()
					{
						Message = $"Werknemer mag niet meer dan de maximaal toegestane {MAX_HOURS_PER_WEEK} uur per week werken!"
					};
				}
			}

			return null;
		}
	}
}
