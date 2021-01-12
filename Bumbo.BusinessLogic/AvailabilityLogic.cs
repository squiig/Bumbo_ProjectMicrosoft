using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.BusinessLogic
{
	public class AvailabilityLogic
	{
		private readonly AvailabilityDataAccess _dataAccess;
		private readonly CalendarLogic _calendarLogic;
		private readonly EmployeeLogic _employeeLogic;
		private readonly ShiftPlannedLogic _shiftPlannedLogic;
		private readonly ShiftPlannedDataAccess _shiftPlannedDataAccess;

		public AvailabilityLogic(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_dataAccess = new AvailabilityDataAccess();
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
			_calendarLogic = new CalendarLogic();
			_shiftPlannedLogic = new ShiftPlannedLogic();
			_shiftPlannedDataAccess = new ShiftPlannedDataAccess();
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
			List<Availability> unsortedAvailabilities = _dataAccess.GetAvailabilitiesByDay(day, branchId);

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

		//These CRUD methods are for use in the employee availabilities screen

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
					context.Availability.Add(new Availability()
						{Employee = currentEmployee, Start = startTime, End = endTime});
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
					context.SchoolSchedules.Add(new SchoolSchedule()
						{Employee = currentEmployee, Start = startTime, End = endTime});
					context.SaveChanges();
				}
			}
		}

		#endregion

		#region Read

		public void GetEmployeeAvailabilitiesForDay(DateTime day, string employeeId, out List<DateTime> startTimes,
			out List<DateTime> endTimes)
		{
			startTimes = new List<DateTime>();
			endTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				startTimes.AddRange(context.Availability
					.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.Availability
					.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.End));
			}
		}

		public void GetEmployeeSchoolScheduleForDay(DateTime day, string employeeId, out List<DateTime> startTimes,
			out List<DateTime> endTimes)
		{
			startTimes = new List<DateTime>();
			endTimes = new List<DateTime>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				startTimes.AddRange(context.SchoolSchedules
					.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.Start));
				endTimes.AddRange(context.SchoolSchedules
					.Where(a => a.EmployeeId.Equals(employeeId) && a.Start.Date == day.Date).Select(a => a.End));
			}
		}

		#endregion

		#region Update

		public void UpdateAvailability(DateTime oldStartTime, DateTime oldEndTime, DateTime newStartTime,
			DateTime newEndTime, string employeeId)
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

		public void UpdateSchoolSchedule(DateTime oldStartTime, DateTime oldEndTime, DateTime newStartTime,
			DateTime newEndTime, string employeeId)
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
				SchoolSchedule schoolSchedule =
					context.SchoolSchedules.Find(currentEmployee.Id, oldStartTime, oldEndTime);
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

		public Dictionary<string, double> CalculateEmployeePlannedPerWeek(List<Availability> availabilities, int week)
		{
			Dictionary<string, double> dictionary = new Dictionary<string, double>();
			foreach (Availability availability in availabilities)
			{
				if (!dictionary.ContainsKey(availability.EmployeeId))
				{
					List<ShiftPlanned> shifts;
					using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
					{
						shifts = context.ShiftsPlanned
							.Where(s => s.EmployeeId == availability.EmployeeId)
							.ToList();
					}

					shifts.Where(s => _calendarLogic.GetIso8601WeekOfYear(s.Begin) == week).ToList();

					double workedTime = 0;

					foreach (ShiftPlanned shiftPlanned in shifts)
					{
						workedTime = workedTime + (shiftPlanned.End - shiftPlanned.Begin).TotalHours;
					}

					dictionary[availability.EmployeeId] = workedTime;
				}
			}

			return dictionary;
		}

		public List<Availability> FilterAvailabilities(List<Availability> availabilities, string filter)
		{
			List<Availability> filteredAvailabilities = new List<Availability>();
			if (filter != null)
			{
				if (filter.Contains("fresh"))
				{
					foreach (Availability availability in availabilities)
					{
						foreach (DepartmentEmployees departmentEmployees in availability.Employee.Departments)
						{
							if (departmentEmployees.DepartmentName.Equals(Helpers.Departments.FRESH))
							{
								filteredAvailabilities.Add(availability);
							}
						}
					}
					return filteredAvailabilities;
				}

				if (filter.Contains("shelves"))
				{
					foreach (Availability availability in availabilities)
					{
						foreach (DepartmentEmployees departmentEmployees in availability.Employee.Departments)
						{
							if (departmentEmployees.DepartmentName.Equals(Helpers.Departments.STOCKING))
							{
								filteredAvailabilities.Add(availability);
							}
						}
					}
					return filteredAvailabilities;
				}

				if (filter.Contains("cash"))
				{
					foreach (Availability availability in availabilities)
					{
						foreach (DepartmentEmployees departmentEmployees in availability.Employee.Departments)
						{
							if (departmentEmployees.DepartmentName.Equals(Helpers.Departments.CASH_DESK))
							{
								filteredAvailabilities.Add(availability);
							}
						}
					}
					return filteredAvailabilities;
				}
			}


			return availabilities;
		}
	}
}
