using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class YoungerMinorMax8HoursPerDay : IWorkingCondition
	{
		public const int YOUNGER_MINOR_MAX_HOURS = 8;

		private readonly GLLHelper _gllHelper = new GLLHelper();
		private readonly TempEmployeeLogic _employeeLogic = new TempEmployeeLogic();

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsYoungerMinor(shift.Employee))
			{
				return null;
			}

			double plannedShiftHoursOnDay = _employeeLogic.GetTotalPlannedShiftHoursOnDay(shift.Employee, shift.Begin.Date, true);
			float schoolHoursOnDay = _employeeLogic.GetSchoolHoursOnDay(shift.EmployeeId, shift.Begin.Date);
			double totalWorkHours = plannedShiftHoursOnDay + schoolHoursOnDay;

			if (totalWorkHours > YOUNGER_MINOR_MAX_HOURS)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer werkt deze dag {totalWorkHours - YOUNGER_MINOR_MAX_HOURS} meer uur/uren (incl. school) dan de toegestane {YOUNGER_MINOR_MAX_HOURS} uur!"
				};
			}

			return null;
		}
	}
}
