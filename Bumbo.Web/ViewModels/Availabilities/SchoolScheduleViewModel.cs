using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels.Availabilities
{
	public class SchoolScheduleViewModel
	{
		public string EmployeeId { get; set; }
		public DateTime Start { get; set; }
		public DateTime End { get; set; }
		public int Repeat { get; set; }
		public string DateString { get; set; }

		public void SetDateString()
		{
			DateString = Start.ToString("ddd dd MMMM", CultureInfo.CreateSpecificCulture("nl-NL"));
		}
	}
}
