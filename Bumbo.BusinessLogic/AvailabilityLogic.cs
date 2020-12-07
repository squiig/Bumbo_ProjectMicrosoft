using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
	public class AvailabilityLogic
	{
		private readonly AvailabilityDataAccess _dataAccess;
		private readonly CalendarLogic _calendarLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly ShiftPlannedLogic _shiftPlannedLogic;

		public AvailabilityLogic(UserManager<IdentityUser> userManager)
		{
			_dataAccess = new AvailabilityDataAccess();
			_employeeLogic = new EmployeeLogic(userManager);
			_calendarLogic = new CalendarLogic();
			_shiftPlannedLogic = new ShiftPlannedLogic(userManager);
		}

		public List<Availability> GetAvailabilitiesByDay(DateTime day, IdentityUser user)
		{
			int branchId = _employeeLogic.GetEmployeeByUserId(user.Id).BranchId;
			return _dataAccess.GetAvailabilitiesByDay(day, branchId);
		}

		public List<Availability> GetAvailabilitiesForSchedule(List<ShiftPlanned> shifts, DateTime day, int branchId)
		{
			_shiftPlannedLogic.RemoveEmptyDate(shifts);

			//get all the availabilities for specific day
			List<Availability> unsortedAvailabilities =_dataAccess.GetAvailabilitiesByDay(day, branchId);

			//This list will be returned with the relevant availabilities
			List<Availability> availabilities = new List<Availability>();

			//Loop through every shift and check it with every availability
			foreach (Availability availability in unsortedAvailabilities)
			{
				bool add = true;
				if (shifts.Count != 0)
				{
					//If a shift time does not match the availability time add it to the list that will be returned
					foreach (ShiftPlanned shift in shifts)
					{
						if (availability.Start.TimeOfDay <= shift.End.TimeOfDay &&
						    availability.End.TimeOfDay >= shift.Begin.TimeOfDay ||
						    availability.Start.TimeOfDay <= shift.End.TimeOfDay &&
						    availability.End.TimeOfDay >= shift.Begin.TimeOfDay)
						{
							add = false;
							break;
						}
					}

					if (!availabilities.Contains(availability) && add)
					{
						availabilities.Add(availability);
					}
				}
				else
				{
					if (!availabilities.Contains(availability))
					{
						availabilities.Add(availability);
					}
				}


			}

			return availabilities;
		}

		public List<Availability> GetAvailabilitiesByWeek(int week, int year, IdentityUser user)
		{
			List<DateTime> weekDates = _calendarLogic.GetDaysOfWeek(week, year);
			List<Availability> availabilities = new List<Availability>();

			foreach (DateTime day in weekDates)
			{
				availabilities.AddRange(GetAvailabilitiesByDay(day, user));
			}

			return availabilities;
		}
	}
}
