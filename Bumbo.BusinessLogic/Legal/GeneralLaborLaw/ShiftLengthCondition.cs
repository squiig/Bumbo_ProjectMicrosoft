using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw
{
	internal class ShiftLengthCondition : IWorkingCondition
	{
		public const int ADULT_MAX_HOURS = 12;
		public const int YOUNGER_MINOR_MAX_HOURS = 8;
		public const int OLDER_MINOR_MAX_HOURS = 9;

		public ICollection<WorkingConditionBreach> Validate(IShift shift)
		{
			List<WorkingConditionBreach> breaches = new List<WorkingConditionBreach>();
			GLLHelper gllHelper = new GLLHelper();
			double hours = GetTotalPlannedShiftHoursOnDate(shift.Employee, shift.Begin.Date, true);

			if (gllHelper.IsAdult(shift.Employee))
			{
				if (hours > ADULT_MAX_HOURS)
				{
					breaches.Add(new WorkingConditionBreach()
					{
						Message = $"Werknemer werkt deze dienst {hours - ADULT_MAX_HOURS} meer uur/uren dan de toegestane {ADULT_MAX_HOURS} uur."
					});
				}
			}

			if (gllHelper.IsYoungerMinor(shift.Employee))
			{
				// TODO: Include school hours in the check
				if (hours > YOUNGER_MINOR_MAX_HOURS)
				{
					breaches.Add(new WorkingConditionBreach()
					{
						Message = $"Minderjarige werknemer werkt deze dienst {hours - YOUNGER_MINOR_MAX_HOURS} meer uur/uren dan de toegestane {YOUNGER_MINOR_MAX_HOURS} uur."
					});
				}
			}

			if (gllHelper.IsOlderMinor(shift.Employee))
			{
				// TODO: Include school hours in the check
				if (hours > OLDER_MINOR_MAX_HOURS)
				{
					breaches.Add(new WorkingConditionBreach()
					{
						Message = $"Minderjarige werknemer werkt deze dienst {hours - OLDER_MINOR_MAX_HOURS} meer uur/uren dan de toegestane {OLDER_MINOR_MAX_HOURS} uur."
					});
				}
			}

			return breaches;
		}

		private double GetTotalPlannedShiftHoursOnDate(Employee employee, DateTime day, bool publishedOnly)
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

		private double GetShiftPortionOnDate(IShift shift, DateTime day)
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
