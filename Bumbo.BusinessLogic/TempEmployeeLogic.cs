using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
	public class TempEmployeeLogic
	{
		public double GetTotalPlannedShiftHoursOnDay(Employee employee, DateTime day, bool publishedOnly)
		{
			double totalHours = 0;
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftPlanned> shiftsPlanned = ctx.ShiftsPlanned.Where(s =>
						(s.IsPublished || !publishedOnly) &&
						s.EmployeeId == employee.Id &&
						(s.Begin.Date.Equals(day.Date) || s.End.Date.Equals(day.Date)))
					.ToList();

				foreach (ShiftPlanned shift in shiftsPlanned)
				{
					totalHours += GetShiftPortionOnDate(shift, day);
				}
			}

			return totalHours;
		}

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

		public float GetSchoolHoursOnDay(string employeeId, DateTime day)
		{
			float schoolHoursOnDay;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<SchoolSchedule> schoolBlocks = ctx.SchoolSchedules
					.Where(s =>
						s.Date.Equals(day.Date) &&
						s.EmployeeId == employeeId)
					.ToList();

				schoolHoursOnDay = schoolBlocks.Sum(s => s.Hours);
			}

			return schoolHoursOnDay;
		}
	}
}
