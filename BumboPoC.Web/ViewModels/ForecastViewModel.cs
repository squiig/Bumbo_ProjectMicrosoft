using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.ViewModels
{
	public class ForecastViewModel
	{
		public DateTime Date { get; set; }
		public int BranchId { get; set; }
		public int CustomersExpected { get; set; }
		public int ColiExpected { get; set; }
		public float EstimatedHoursVers { get; set; }
		public float EstimatedHoursVakkenvullen { get; set; }
		public float EstimatedHoursKassa { get; set; }

		public float MinPeopleNeededVers => EstimatedHoursVers / 12; // langst toegestane dienstlengte
		public float MinPeopleNeededVakkenvullen => EstimatedHoursVakkenvullen / 12;
		public float MinPeopleNeededKassa => EstimatedHoursKassa / 12;
	}
}
