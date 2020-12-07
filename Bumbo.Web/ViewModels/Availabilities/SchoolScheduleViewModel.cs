using System;
using System.Collections.Generic;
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
	}
}
