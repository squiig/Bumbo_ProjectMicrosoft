using System;
using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels.Schedule
{
	public class ScheduleDetailsViewModel : BasicWeekNavigationViewModel
	{
		public List<ShiftPlanned> PlannedShifts { get; set; }
		public List<Availability> Availabilities { get; set; }
		public List<Employee> Employees { get; set; }
		public ShiftPlanned ShiftForFresh { get; set; }

		public ShiftPlanned ShiftForCashDesk { get; set; }

		public ShiftPlanned ShiftForShelves { get; set; }

		public Dictionary<string, double> PlannedTimePerEmployee { get; set; }

		public string Filter { get; set; }

	}
}
