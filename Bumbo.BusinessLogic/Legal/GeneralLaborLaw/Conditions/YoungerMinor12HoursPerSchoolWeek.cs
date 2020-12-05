using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class YoungerMinor12HoursPerSchoolWeek : IWorkingCondition
	{
		public const int YOUNGER_MINOR_MAX_HOURS_PER_SCHOOL_WEEK = 12;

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
				bool isSchoolWeek = ctx.SchoolSchedules.Any(s =>
					s.EmployeeId == shift.EmployeeId &&
					_calendar.GetIso8601WeekOfYear(s.Start) == _calendar.GetIso8601WeekOfYear(shift.Begin));

				if (!isSchoolWeek)
				{
					return null;
				}

				double hoursThisWeek = ctx.ShiftsPlanned.Where(s =>
						s.EmployeeId == shift.EmployeeId &&
						s.IsPublished &&
						_calendar.GetIso8601WeekOfYear(s.Begin) == _calendar.GetIso8601WeekOfYear(shift.Begin))
					.Sum(s => s.End.Subtract(s.Begin).TotalHours);

				if (hoursThisWeek > YOUNGER_MINOR_MAX_HOURS_PER_SCHOOL_WEEK)
				{
					return new WorkingConditionBreach()
					{
						Message = $"Werknemer mag niet meer dan de maximaal toegestane {YOUNGER_MINOR_MAX_HOURS_PER_SCHOOL_WEEK} uur per schoolweek werken!"
					};
				}
			}

			return null;
		}
	}
}
