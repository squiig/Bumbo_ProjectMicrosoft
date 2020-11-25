using System.Collections;
using System.Collections.Generic;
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
			double hours = shift.End.Subtract(shift.Begin).TotalHours;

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
	}
}
