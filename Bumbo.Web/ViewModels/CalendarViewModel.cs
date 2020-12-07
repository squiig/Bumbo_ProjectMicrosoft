using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels
{
	public class CalendarViewModel
	{
		public List<DateTime> DaysOfWeek { get; set; }
		public int Week { get; set; }
		public int Year { get; set; }
		public Dictionary<int, int> NextTenWeeks { get; set; }
	}
}
