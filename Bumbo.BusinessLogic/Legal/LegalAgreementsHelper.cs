using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal
{
	public class LegalAgreementsHelper
	{
		public List<WorkingConditionBreach> ValidateShift(IShift shift, IConditionsAgreement agreement)
		{
			List<WorkingConditionBreach> totalBreaches = new List<WorkingConditionBreach>();
			foreach (IWorkingCondition condition in agreement.Conditions)
			{
				ICollection<WorkingConditionBreach> breaches = condition.Validate(shift);
				if (breaches.Count > 0)
				{
					totalBreaches.AddRange(breaches);
				}
			}

			return totalBreaches;
		}

		//TODO: everything below this line needs to become its own IWorkingCondition under GeneralLaborLaw
		
		public bool HasLegalPlannedWorkweek(Employee employee, int week, bool publishedOnly)
		{
			if (IsYoungerMinor(employee))
			{
				bool isLegal = false;
				using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
				{
					List<ShiftPlanned> recentShifts = ctx.ShiftsPlanned
						.Where(s => s.EmployeeId == employee.Id
						            && (s.IsPublished || !publishedOnly)
						            && _calendar.GetIso8601WeekOfYear(s.Begin) == week)
						.ToList();

					if (recentShifts == null || recentShifts.Count == 0)
					{
						isLegal = true;
					}
					else
					{
						if (recentShifts.Select(s => s.Begin.Date).Distinct().Count() <= YOUNGER_MINOR_MAX_DAYS_PER_WEEK)
						{
							isLegal = true;
						}
					}
				}

				return isLegal;

				// then also check if this is a school week, and if the total sum of hours that week are below the max allowed for school weeks
			}

			return true;
		}

		public bool HasLegalAverageHoursSoFar(IShift shift)
		{
			if (IsOlderMinor(shift.Employee))
			{
				bool isLegal = false;
				using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
				{
					List<ShiftWorked> recentShifts = ctx.ShiftsWorked
						.Where(s => s.EmployeeId == shift.EmployeeId
									&& s.IsApproved
						            && DateTime.Today.Subtract(s.Begin).Days < OLDER_MINOR_MAX_AVERAGE_HOURS_WEEK_SPAN)
						.ToList();

					if (recentShifts == null || recentShifts.Count == 0)
					{
						isLegal = true;
					}
					else
					{
						double averageHours = recentShifts.Sum(s => s.End.Subtract(s.Begin).TotalHours) / OLDER_MINOR_MAX_AVERAGE_HOURS_WEEK_SPAN;
						if (averageHours < OLDER_MINOR_MAX_AVERAGE_HOURS_PER_WEEK_SPAN)
						{
							isLegal = true;
						}
					}
				}

				return isLegal;
			}

			return true;
		}

		public bool AreShiftTimesLegal(IShift shift)
		{
			if (IsYoungerMinor(shift.Employee) && shift.End.TimeOfDay.TotalHours > YOUNGER_MINOR_MAX_SHIFT_HOUR)
			{
				return false;
			}

			return true;
		}

		private bool HasLegalWeeklyHourAmount(Employee employee, int week)
		{
			// inner join employee with shifts that week and check if the sum of hours are below the max hours per week

			return false;
		}
	}
}
