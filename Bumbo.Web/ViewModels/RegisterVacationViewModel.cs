using System;
using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class RegisterVacationViewModel
	{
		public string EmployeeId { get; set; }
		public string EmployeeFullName { get; set; }
		public DateTime Start { get; set; }
		public DateTime End { get; set; }

		public IDictionary<DateTime, DateTime> Vacations { get; set; }

		public Vacation ToVacation ()
		{
			return new Vacation()
			{
				EmployeeId = EmployeeId,
				Start = Start,
				End= End,
			};
		}
	}
}
