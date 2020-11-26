using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class OlderMinorMax9HoursPerDay : IWorkingCondition
	{
		public const int OLDER_MINOR_MAX_HOURS = 9;

		private readonly GLLHelper _gllHelper = new GLLHelper();

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsOlderMinor(shift.Employee))
			{
				return null;
			}

			double hours = _gllHelper.GetTotalPlannedShiftHoursOnDay(shift.Employee, shift.Begin.Date, true);

			// TODO: Include school hours in the check
			if (hours > OLDER_MINOR_MAX_HOURS)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer werkt deze dag {hours - OLDER_MINOR_MAX_HOURS} meer uur/uren dan de toegestane {OLDER_MINOR_MAX_HOURS} uur!"
				};
			}

			return null;
		}
	}
}
