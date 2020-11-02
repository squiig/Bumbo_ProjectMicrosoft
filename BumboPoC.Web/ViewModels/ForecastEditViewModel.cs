using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.ViewModels
{
	public class ForecastEditViewModel
	{
		public int Week { get; set; }
		public List<string> DepartmentNames { get; set; }
		public List<ForecastViewModel> Forecasts { get; set; }
	}
}
