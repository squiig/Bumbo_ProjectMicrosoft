using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw.Conditions
{
	internal class YoungerMinorMax7PM : IWorkingCondition
	{
		public const int YOUNGER_MINOR_MAX_SHIFT_HOUR = 19; // 7:00 pm

		private readonly GLLHelper _gllHelper = new GLLHelper();

		public WorkingConditionBreach Validate(IShift shift)
		{
			if (!_gllHelper.IsYoungerMinor(shift.Employee))
			{
				return null;
			}

			if (shift.End.TimeOfDay.TotalHours > YOUNGER_MINOR_MAX_SHIFT_HOUR)
			{
				return new WorkingConditionBreach()
				{
					Message = $"Werknemer mag niet later werken dan {YOUNGER_MINOR_MAX_SHIFT_HOUR}:00 uur!"
				};
			}

			return null;
		}
	}
}
