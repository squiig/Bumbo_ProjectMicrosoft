using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class YoungerMinorMax8HoursPerDay : IWorkingCondition
	{
		public const int YOUNGER_MINOR_MAX_HOURS = 8;

		private readonly GLLHelper _gllHelper = new GLLHelper();

		public WorkingConditionBreach Validate(IShift shift)
		{
			double hours = _gllHelper.GetTotalPlannedShiftHoursOnDay(shift.Employee, shift.Begin.Date, true);

			if (!_gllHelper.IsYoungerMinor(shift.Employee))
			{
				return null;
			}

			// TODO: Include school hours in the check
			if (hours > YOUNGER_MINOR_MAX_HOURS)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer werkt deze dag {hours - YOUNGER_MINOR_MAX_HOURS} meer uur/uren dan de toegestane {YOUNGER_MINOR_MAX_HOURS} uur!"
				};
			}

			return null;
		}
	}
}
