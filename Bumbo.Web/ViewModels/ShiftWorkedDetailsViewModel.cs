using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class ShiftWorkedDetailsViewModel
	{
		public ShiftWorked ShiftWorked { get; set; }
		public string RedirectToWeek { get; set; }
		public int MinutesOfBreak { get; set; }
		public decimal SurchargePercentage { get; set; }
	}
}
