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
		private readonly TempEmployeeLogic _employeeLogic = new TempEmployeeLogic();

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsOlderMinor(shift.Employee))
			{
				return null;
			}

			double plannedShiftHoursOnDay = _employeeLogic.GetTotalPlannedShiftHoursOnDay(shift.Employee, shift.Begin.Date, true);
			float schoolHoursOnDay = _employeeLogic.GetSchoolHoursOnDay(shift.EmployeeId, shift.Begin.Date);
			double totalWorkHours = plannedShiftHoursOnDay + schoolHoursOnDay;

			if (totalWorkHours > OLDER_MINOR_MAX_HOURS)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer werkt deze dag {totalWorkHours - OLDER_MINOR_MAX_HOURS} meer uur/uren (incl. school) dan de toegestane {OLDER_MINOR_MAX_HOURS} uur!"
				};
			}

			return null;
		}
	}
}
