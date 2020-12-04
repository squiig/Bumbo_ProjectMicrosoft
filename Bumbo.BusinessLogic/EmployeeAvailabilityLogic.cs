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
	public class EmployeeAvailabilityLogic
	{
		private UserManager<IdentityUser> _userManager;
		private CalendarLogic _calendarLogic;
		private EmployeeQueries _queries;

		public EmployeeAvailabilityLogic(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_calendarLogic = new CalendarLogic();
			_queries = new EmployeeQueries();
		}

		//public void GetAllAvailabilities(int week, int year, ClaimsPrincipal currentUser, out List<DateTime> allStartTimes, out List<DateTime> allEndTimes)
		//{
		//	List<DateTime> weekDates = _calendarLogic.GetDaysOfWeek(week, year);
		//	allStartTimes = new List<DateTime>();
		//	allEndTimes = new List<DateTime>();
		//	using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
		//	{
		//		Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
		//		foreach (DateTime checkDate in weekDates)
		//		{
		//			List<DateTime> startTimesAvailability;
		//			List<DateTime> endTimesAvailability;
		//			List<DateTime> startTimesSchool;
		//			List<DateTime> endTimesSchool;
		//			GetAvailabilitiesForDay(checkDate, currentEmployee, out startTimesAvailability, out endTimesAvailability);
		//			if (startTimesAvailability.Count == 0)
		//			{
		//				startTimesAvailability.Add(new DateTime(checkDate.Year, checkDate.Month, checkDate.Day, 0, 0, 0));
		//				endTimesAvailability.Add(new DateTime(checkDate.Year, checkDate.Month, checkDate.Day, 23, 59, 59));
		//			}
		//			GetSchoolScheduleForDay(checkDate, currentEmployee, out startTimesSchool, out endTimesSchool);
		//			for (int i = 0; i < startTimesAvailability.Count; i++)
		//			{
		//				DateTime nextStartTimeSchool = GetNextSchoolStart(startTimesAvailability[i], startTimesSchool);
		//				DateTime previousEndTimeSchool = GetPreviousSchoolEnd(endTimesAvailability[i], endTimesSchool);
		//				if (nextStartTimeSchool < previousEndTimeSchool) { }
		//				//TODO finish this
		//			}
		//		}
		//	}
		//}

		//public DateTime GetNextSchoolStart(DateTime dateTime, List<DateTime> startTimesSchool)
		//{
		//	foreach (DateTime start in startTimesSchool)
		//	{
		//		if (start >= dateTime)
		//		{
		//			return start;
		//		}
		//	}
		//	return new DateTime();
		//}

		//public DateTime GetPreviousSchoolEnd(DateTime dateTime, List<DateTime> endTimesSchool)
		//{
		//	foreach (DateTime end in endTimesSchool)
		//	{
		//		if (end <= dateTime)
		//		{
		//			return end;
		//		}
		//	}
		//	return new DateTime();
		//}

		#region Create
		public void AddAvailability(DateTime startTime, DateTime endTime, ClaimsPrincipal currentUser)
		{
			if (endTime <= startTime)
			{
				return;
			}
			if (endTime.Date > startTime.Date)
			{
				endTime = new DateTime(startTime.Year, startTime.Month, startTime.Day, 23, 59, 59);
			}
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				if (context.Availability.Find(currentEmployee.Id, startTime, endTime) == null)
				{
					context.Availability.Add(new Availability() { Employee = currentEmployee, Start = startTime, End = endTime });
					context.SaveChanges();
				}
			}
		}

		public void AddSchoolSchedule(DateTime startTime, DateTime endTime, ClaimsPrincipal currentUser)
		{
			if (endTime <= startTime)
			{
				return;
			}
			if (endTime.Date > startTime.Date)
			{
				endTime = new DateTime(startTime.Year, startTime.Month, startTime.Day, 23, 59, 59);
			}
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				if (context.SchoolSchedules.Find(currentEmployee.Id, startTime, endTime) == null)
				{
					context.SchoolSchedules.Add(new SchoolSchedule() { Employee = currentEmployee, Start = startTime, End = endTime });
					context.SaveChanges();
				}
			}
		}
		#endregion

		#region Read
		public void GetAvailabilitiesForDay(DateTime day, string employeeId, out List<DateTime> startTimes, out List<DateTime> endTimes)
		{
			startTimes = new List<DateTime>();
			endTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				//Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				startTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.End));

			}
		}

		public void GetSchoolScheduleForDay(DateTime day, string employeeId, out List<DateTime> startTimes, out List<DateTime> endTimes)
		{
			startTimes = new List<DateTime>();
			endTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				//Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				startTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.Availability.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.End));

			}
		}
		#endregion

		#region Update
		public void UpdateAvailability(DateTime oldStartTime, DateTime oldEndTime, DateTime newStartTime, DateTime newEndTime, ClaimsPrincipal currentUser)
		{
			if (newEndTime <= newStartTime)
			{
				return;
			}
			if (newEndTime.Date > newStartTime.Date)
			{
				newEndTime = new DateTime(newStartTime.Year, newStartTime.Month, newStartTime.Day, 23, 59, 59);
			}
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				Availability availability = context.Availability.Find(currentEmployee.Id, oldStartTime, oldEndTime);
				context.Entry(availability);
				if (context.Availability.Find(currentEmployee.Id, newStartTime, newEndTime) == null)
				{
					availability.Start = newStartTime;
					availability.End = newEndTime;
				}
				context.Availability.Update(availability);
				context.SaveChanges();
			}
		}

		public void UpdateSchoolSchedule(DateTime oldStartTime, DateTime oldEndTime, DateTime newStartTime, DateTime newEndTime, ClaimsPrincipal currentUser)
		{
			if (newEndTime <= newStartTime)
			{
				return;
			}
			if (newEndTime.Date > newStartTime.Date)
			{
				newEndTime = new DateTime(newStartTime.Year, newStartTime.Month, newStartTime.Day, 23, 59, 59);
			}
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				SchoolSchedule schoolSchedule = context.SchoolSchedules.Find(currentEmployee.Id, oldStartTime, oldEndTime);
				context.Entry(schoolSchedule);
				if (context.SchoolSchedules.Find(currentEmployee.Id, newStartTime, newEndTime) == null)
				{
					schoolSchedule.Start = newStartTime;
					schoolSchedule.End = newEndTime;
				}
				context.SchoolSchedules.Update(schoolSchedule);
				context.SaveChanges();
			}
		}
		#endregion

		#region Delete
		public void DeleteAvailability(DateTime startTime, DateTime endTime, ClaimsPrincipal currentUser)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				Availability availability = context.Availability.Find(currentEmployee.Id, startTime, endTime);
				if (availability != null)
				{
					context.Availability.Remove(availability);
					context.SaveChanges();
				}
			}
		}
		public void DeleteSchoolSchedule(DateTime startTime, DateTime endTime, ClaimsPrincipal currentUser)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = _queries.GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id, context);
				SchoolSchedule schoolSchedule = context.SchoolSchedules.Find(currentEmployee.Id, startTime, endTime);
				if (schoolSchedule != null)
				{
					context.SchoolSchedules.Remove(schoolSchedule);
					context.SaveChanges();
				}
			}
		}
		#endregion
	}
}
