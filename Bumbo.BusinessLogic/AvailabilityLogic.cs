using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace Bumbo.BusinessLogic
{
	public class AvailabilityLogic
	{
		private UserManager<IdentityUser> _userManager;
		private CalendarLogic _calendarLogic;
		private EmployeeQueries _queries;

		public AvailabilityLogic()
		{
			_calendarLogic = new CalendarLogic();
			_queries = new EmployeeQueries();
		}

		public AvailabilityLogic(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_calendarLogic = new CalendarLogic();
			_queries = new EmployeeQueries();
		}

		public void GetAllAvailabilities(int week, int year, ClaimsPrincipal currentUser, out List<DateTime> allStartTimes, out List<DateTime> allEndTimes)
		{
			List<DateTime> weekDates = _calendarLogic.GetDaysOfWeek(week, year);
			allStartTimes = new List<DateTime>();
			allEndTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				string currentEmployeeId = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context).Id;
				foreach (DateTime checkDate in weekDates)
				{
					List<DateTime> startTimes;
					List<DateTime> endTimes;
					GetAvailabilitiesForDay(checkDate, currentEmployeeId, out startTimes, out endTimes);
					allStartTimes.AddRange(startTimes);
					allEndTimes.AddRange(endTimes);
					allStartTimes.AddRange(context.SchoolSchedules.Where(s => s.EmployeeId.Equals(currentEmployeeId) && s.Start.Date == checkDate).Select(s => s.Start));
				}
			}
		}

		public List<Availability> GetAvailabilityListForSchedule(List<ShiftPlanned> shifts, DateTime day, IdentityUser user)
		{
			new ShiftPlannedLogic().RemoveEmptyDate(shifts);
			//get all the availabilities for specific day
			List<Availability> unsortedAvailabilities = new AvailabilityDataAccess().GetAvailabilitiesForDay(day, user);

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

		public void GetAvailabilitiesForDay(DateTime day, string currentEmployeeId, out List<DateTime> startTimes, out List<DateTime> endTimes)
		{
			startTimes = new List<DateTime>();
			endTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				startTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(currentEmployeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(currentEmployeeId) && a.Start.Date == day.Date).Select(a => a.End));

			}
		}

		public void GetAvailabilitiesForDayFromSchoolSchedule(DateTime day, string currentEmployeeId, out List<DateTime> startTimes, out List<DateTime> endTimes)
		{
			startTimes = new List<DateTime>();
			endTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				startTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(currentEmployeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(currentEmployeeId) && a.Start.Date == day.Date).Select(a => a.End));

			}
		}
	}
}
