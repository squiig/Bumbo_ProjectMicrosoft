using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class Max12HoursPerShift : IWorkingCondition
	{
		public const int ADULT_MAX_HOURS = 12;

		private readonly GLLHelper _gllHelper = new GLLHelper();
		private readonly EmployeeLogic _employeeLogic;

		public Max12HoursPerShift(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
		}

		public WorkingConditionBreach Validate(IShift shift)
		{
			double hours = _employeeLogic.GetTotalPlannedShiftHoursOnDay(shift.EmployeeId, shift.Begin.Date, true);

			if (hours > ADULT_MAX_HOURS)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer werkt deze dienst {hours - ADULT_MAX_HOURS} meer uur/uren dan de toegestane {ADULT_MAX_HOURS} uur."
				};
			}

			return null;
		}
	}
}
