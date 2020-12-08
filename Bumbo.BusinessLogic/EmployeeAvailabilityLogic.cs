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

		public EmployeeAvailabilityLogic(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_calendarLogic = new CalendarLogic();
		}

		#region Create
		public void AddAvailability(DateTime startTime, DateTime endTime, string employeeId)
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
				Employee currentEmployee = context.Employees.Find(employeeId);
				if (context.Availability.Find(currentEmployee.Id, startTime, endTime) == null)
				{
					context.Availability.Add(new Availability() { Employee = currentEmployee, Start = startTime, End = endTime });
					context.SaveChanges();
				}
			}
		}

		public void AddSchoolSchedule(DateTime startTime, DateTime endTime, string employeeId)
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
				Employee currentEmployee = context.Employees.Find(employeeId);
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
				startTimes.AddRange(context.SchoolSchedules.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.SchoolSchedules.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.End));

			}
		}
		#endregion

		#region Update
		public void UpdateAvailability(DateTime oldStartTime, DateTime oldEndTime, DateTime newStartTime, DateTime newEndTime, string employeeId)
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
				Employee currentEmployee = context.Employees.Find(employeeId);
				Availability availability = context.Availability.Find(currentEmployee.Id, oldStartTime, oldEndTime);
				if (context.Availability.Find(currentEmployee.Id, newStartTime, newEndTime) == null)
				{
					context.Availability.Remove(availability);
					context.SaveChanges();
					AddAvailability(newStartTime, newEndTime, employeeId);
				}
				context.SaveChanges();
			}
		}

		public void UpdateSchoolSchedule(DateTime oldStartTime, DateTime oldEndTime, DateTime newStartTime, DateTime newEndTime, string employeeId)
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
				Employee currentEmployee = context.Employees.Find(employeeId);
				SchoolSchedule schoolSchedule = context.SchoolSchedules.Find(currentEmployee.Id, oldStartTime, oldEndTime);
				if (context.SchoolSchedules.Find(currentEmployee.Id, newStartTime, newEndTime) == null)
				{
					context.SchoolSchedules.Remove(schoolSchedule);
					context.SaveChanges();
					AddSchoolSchedule(newStartTime, newEndTime, employeeId);
				}
				context.SaveChanges();
			}
		}
		#endregion

		#region Delete
		public void DeleteAvailability(DateTime startTime, DateTime endTime, string employeeId)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = context.Employees.Find(employeeId);
				Availability availability = context.Availability.Find(currentEmployee.Id, startTime, endTime);
				if (availability != null)
				{
					context.Availability.Remove(availability);
					context.SaveChanges();
				}
			}
		}
		public void DeleteSchoolSchedule(DateTime startTime, DateTime endTime, string employeeId)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee currentEmployee = context.Employees.Find(employeeId);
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
