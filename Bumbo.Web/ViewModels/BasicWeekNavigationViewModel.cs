using System;

namespace Bumbo.Web.ViewModels
{
	public class BasicWeekNavigationViewModel
	{
		public DateTime Day { get; set; }
		public int CurrentDay { get; set; }
		public int Week { get; set; }
		public int Year { get; set; }
		public int PrevDay { get; set; }
		public int NextDay { get; set; }
	}
}
