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
	class AvailabilityLogic
	{
		private UserManager<IdentityUser> _userManager;
		private CalendarLogic _calendarLogic;
		private EmployeeQueries _queries;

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
