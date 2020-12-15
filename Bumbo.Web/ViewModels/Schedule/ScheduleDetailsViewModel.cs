using System;
using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels.Schedule
{
	public class ScheduleDetailsViewModel
	{
		public DateTime Day { get; set; }
		public List<ShiftPlanned> PlannedShifts { get; set; }
		public List<Availability> Availabilities { get; set; }
		public List<Employee> Employees { get; set; }
		public int CurrentDay { get; set; }
		public int Week { get; set; }
		public int Year { get; set; }
		public int PrevDay { get; set; }
		public int NextDay { get; set; }
		public ShiftPlanned ShiftForFresh { get; set; }

		public ShiftPlanned ShiftForCashDesk { get; set; }

		public ShiftPlanned ShiftForShelves { get; set; }

		public Dictionary<string, double> PlannedTimePerEmployee { get; set; }

	}
}
