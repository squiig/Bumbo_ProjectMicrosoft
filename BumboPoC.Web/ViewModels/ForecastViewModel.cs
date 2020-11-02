using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.ViewModels
{
	public class ForecastViewModel
	{
		public DateTime Date { get; set; }
		public string DepartmentName { get; set; }
		public int Customers_Expected { get; set; }
		public int Coli_Expected { get; set; }
		public float Hours_Needed { get; set; }
	}
}
