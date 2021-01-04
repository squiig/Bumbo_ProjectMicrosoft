using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels.WorkedHours
{
	public class DetailsViewModel : BasicWeekNavigationViewModel
	{
		public List<ShiftWorked> ShiftsWorked { get; set; }

		public ShiftWorked EditShift { get; set; }

	}
}
