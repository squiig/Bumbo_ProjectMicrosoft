using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.ViewModels
{
	public class ForecastViewModel
	{
		public int CustomersExpected { get; set; }
		public int ColiExpected { get; set; }
		public float HoursNeededVers { get; set; }
		public float HoursNeededVakkenvullen { get; set; }
		public float HoursNeededKassa { get; set; }

		public float PeopleNeededVers => HoursNeededVers / 12;
		public float PeopleNeededVakkenvullen => HoursNeededVakkenvullen / 12;
		public float PeopleNeededKassa => HoursNeededKassa / 12;
	}
}
