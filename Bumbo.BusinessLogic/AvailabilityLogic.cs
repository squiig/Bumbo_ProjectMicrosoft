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
		private readonly UserManager<IdentityUser> _userManager;
		private readonly CalendarLogic _calendarLogic;
		private readonly AvailabilityDataAccess _dataAccess;
		private readonly EmployeeLogic _employeeLogic;

		public AvailabilityLogic()
		{
			_dataAccess = new AvailabilityDataAccess();
			_employeeLogic = new EmployeeLogic();
		}

		public AvailabilityLogic(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
			_calendarLogic = new CalendarLogic();
			_dataAccess = new AvailabilityDataAccess();
			_employeeLogic = new EmployeeLogic();
		}

		public List<Availability> GetAvailabilitiesByDay(DateTime day, IdentityUser user)
		{
			int branchId = _employeeLogic.GetEmployeeByUserId(user.Id).BranchId;
			return _dataAccess.GetAvailabilitiesByDay(day, branchId);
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
