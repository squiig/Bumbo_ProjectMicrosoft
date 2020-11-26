using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class Max12HoursPerShift : IWorkingCondition
	{
		public const int ADULT_MAX_HOURS = 12;

		private readonly GLLHelper _gllHelper = new GLLHelper();

		public WorkingConditionBreach Validate(IShift shift)
		{
			double hours = _gllHelper.GetTotalPlannedShiftHoursOnDay(shift.Employee, shift.Begin.Date, true);

			if (hours > ADULT_MAX_HOURS)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer werkt deze dienst {hours - ADULT_MAX_HOURS} meer uur/uren dan de toegestane {ADULT_MAX_HOURS} uur."
				};
			}

			//if (_gllHelper.IsOlderMinor(shift.Employee))
			//{
			//	// TODO: Include school hours in the check
			//	if (hours > OLDER_MINOR_MAX_HOURS)
			//	{
			//		breaches.Add(new WorkingConditionBreach()
			//		{
			//			Message = $"Minderjarige werknemer werkt deze dienst {hours - OLDER_MINOR_MAX_HOURS} meer uur/uren dan de toegestane {OLDER_MINOR_MAX_HOURS} uur."
			//		});
			//	}
			//}

			return null;
		}
	}
}
