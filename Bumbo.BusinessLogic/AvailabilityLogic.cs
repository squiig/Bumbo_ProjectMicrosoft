using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
	public class AvailabilityLogic
	{
		public List<Availability> GetAvailablityListForSchedule(List<ShiftPlanned> shifts, DateTime day, IdentityUser user)
		{
			new ShiftPlannedLogic().RemoveEmptyDate(shifts);
			//get all the availabilities for specific day
			List<Availability> unsortedAvailabilities = new AvailabilityDataAcces().GetAvailabilitiesForDay(day, user);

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
	}
}
