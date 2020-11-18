using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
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

		//Remove the default empty plannedShift
		public void RemoveEmptyDate()
		{
			foreach (ShiftPlanned plannedShift in PlannedShifts)
			{
				if (plannedShift.Begin.Equals(plannedShift.End))
				{
					PlannedShifts.Remove(plannedShift);
					return;
				}
			}
		}

		//Remove from availabilities if that employee is already planned in a shift
		public void RemoveEmployeeAvailable()
		{
			foreach (ShiftPlanned shift in PlannedShifts)
			{
				foreach (Availability availability in Availabilities.ToList())
				{
					if (availability.EmployeeId.Equals(shift.EmployeeId))
					{
						Availabilities.Remove(availability);
					}
				}
			}
		}
	}
}
