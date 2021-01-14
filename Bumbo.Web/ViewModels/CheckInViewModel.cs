using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class CheckInViewModel
	{
		public DateTime CheckIn { get; set; }
		public DateTime CheckOut { get; set; }
		public string CheckInString { get; set; }
		public Department Department { get; set; }
		public List<Department> Departments { get; set; }

		public void SetCheckInString()
		{
			CheckInString = CheckIn.ToString("ddd dd MMMM HH:mm:ss", CultureInfo.CreateSpecificCulture("nl-NL"));
		}
	}
}
