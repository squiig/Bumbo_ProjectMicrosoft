using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class OlderMinorMax9HoursPerDay : IWorkingCondition
	{
		public const int OLDER_MINOR_MAX_HOURS = 9;

		private readonly GLLHelper _gllHelper = new GLLHelper();
		private readonly EmployeeLogic _employeeLogic;

		public OlderMinorMax9HoursPerDay(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
		}

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsOlderMinor(shift.Employee))
			{
				return null;
			}

			double plannedShiftHoursOnDay = _employeeLogic.GetTotalPlannedShiftHoursOnDay(shift.EmployeeId, shift.Begin.Date, true);
			double schoolHoursOnDay = _employeeLogic.GetSchoolHoursOnDay(shift.EmployeeId, shift.Begin.Date);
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
