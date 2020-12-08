using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class EmployeeSchedule
	{
		public Dictionary<string, List<ShiftPlanned>> ShiftsPlanned { get; set; }
		public List<string> ShiftWeeks { get; set; }
		public string ShowShiftsOfWeek { get; set; }
	}
}
