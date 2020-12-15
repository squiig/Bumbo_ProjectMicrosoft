using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class ShiftsWorkedViewModel
	{
		public Dictionary<string, List<ShiftWorked>> ShiftsWorked { get; set; }
		public List<string> ShiftWeeks { get; set; }
		public string ShowShiftsOfWeek { get; set; }
	}
}
