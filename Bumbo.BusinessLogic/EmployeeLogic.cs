using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Bumbo.BusinessLogic
{
    public class EmployeeLogic
    {
	    private readonly ShiftPlannedLogic _shiftPlannedLogic;
	    private readonly UserManager<IdentityUser> _userManager;

	    public EmployeeLogic(UserManager<IdentityUser> userManager)
	    {
		    _shiftPlannedLogic = new ShiftPlannedLogic();
		    _userManager = userManager;
	    }

		public Employee GetEmployee(string employeeId)
		{
			Employee employee;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees.Find(employeeId);
			}

			return employee;
		}

		public Employee GetEmployeeByUserId(string userId)
		{
			Employee employee;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees.FirstOrDefault(e => e.UserId.Equals(userId));
			}

			return employee;
		}

		public List<Employee> GetAllEmployees()
		{
			List<Employee> employees;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employees = context.Employees.ToList();
			}

			return employees;
		}

		public void UpdateEmployee(string employeeId, Bumbo.BusinessLogic.Models.Employee employee)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee oldEmployee = context.Employees.Find(employeeId);
				context.Entry(oldEmployee);
				oldEmployee.FirstName = employee.FirstName;
				oldEmployee.Infix = employee.Infix;
				oldEmployee.LastName = employee.LastName;
				oldEmployee.Birthdate = employee.Birthdate;
				oldEmployee.PostalCode = employee.PostalCode;
				oldEmployee.HouseNumber = employee.HouseNumber;
				oldEmployee.PhoneNumber = employee.PhoneNumber;
				oldEmployee.Email = employee.Email;
				oldEmployee.EmploymentDate = employee.EmploymentDate;
				oldEmployee.Scale = employee.Scale;
				oldEmployee.Function = context.Functions.Find(employee.Function);
				context.Employees.Update(oldEmployee);
				context.SaveChanges();
			}
		}

		public void UpdateEmployeeIsSick(string employeeId)
		{
			using ApplicationDbContext context = new ContextFactory().CreateDbContext(null);
			Employee employee = context.Employees.FirstOrDefault(e => e.Id == employeeId);
			if (employee != null)
			{
				employee.IsSick = !employee.IsSick;
			}

			context.SaveChanges();
		}

		public void RegisterVacation(Vacation vacation)
		{
			using ApplicationDbContext context = new ContextFactory().CreateDbContext(null);
			context.Vacations.Add(vacation);
			context.SaveChanges();
		}

		public double GetTotalPlannedShiftHoursOnDay(string employeeId, DateTime day, bool publishedOnly)
		{
			double totalHours = 0;
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftPlanned> shiftsPlanned = ctx.ShiftsPlanned.Where(s =>
						(s.IsPublished || !publishedOnly) &&
						s.EmployeeId == employeeId &&
						(s.Begin.Date.Equals(day.Date) || s.End.Date.Equals(day.Date)))
					.ToList();

				foreach (ShiftPlanned shift in shiftsPlanned)
				{
					totalHours += _shiftPlannedLogic.GetShiftPortionOnDate(shift, day);
				}
			}

			return totalHours;
		}

		public double GetSchoolHoursOnDay(string employeeId, DateTime day)
		{
			double schoolHoursOnDay;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<SchoolSchedule> schoolBlocks = ctx.SchoolSchedules
					.Where(s =>
						s.Start.Date.Equals(day.Date) &&
						s.EmployeeId == employeeId)
					.ToList();

				schoolHoursOnDay = schoolBlocks.Sum(s => s.End.Subtract(s.Start).TotalHours);
			}

			return schoolHoursOnDay;
		}

		public Employee GetEmployeeByUser(ClaimsPrincipal claimsPrincipal)
        {
	        IdentityUser user = _userManager.FindByNameAsync(claimsPrincipal.Identity.Name).Result;
	        Employee employee;
	        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
	        {
		        employee = context.Employees.FirstOrDefault(e => e.UserId == user.Id);
	        }

	        return employee;
        }

        public List<string> GetWeeksWithShiftsWorked(ClaimsPrincipal user)
        {
	        Dictionary<string, List<ShiftWorked>> shifts = ShiftsWorkedByEmployee(user);
	        return shifts.Keys.ToList();
        }

        public List<string> GetWeeksWithShiftsWorked(Dictionary<string, List<ShiftWorked>> shifts) => shifts.Keys.ToList();

	    public Dictionary<string, List<ShiftWorked>> ShiftsWorkedByEmployee(ClaimsPrincipal user)
        {
	        List<ShiftWorked> shiftsWorked;
	        Dictionary<string, List<ShiftWorked>> shiftsWorkedPerWeek = new Dictionary<string, List<ShiftWorked>>();
	        Employee employee = GetEmployeeByUser(user);
	        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
	        {
		        shiftsWorked = context.ShiftsWorked.Where(s => s.EmployeeId == employee.Id).ToList();
		        context.Dispose();
	        }

	        foreach (ShiftWorked shiftWorked in shiftsWorked)
	        {
		        string key = "";
		        Calendar cal = CultureInfo.CurrentCulture.Calendar;
		        int week = cal.GetWeekOfYear(shiftWorked.Begin, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
		        if (shiftWorked.Begin.Year != DateTime.Now.Year)
		        {
			        key = $"{week.ToString()} - {shiftWorked.Begin.Year}";
		        }
		        else
		        {
			        key = week.ToString();
		        }

		        if (shiftsWorkedPerWeek.ContainsKey(key))
		        {
			        shiftsWorkedPerWeek[key].Add(shiftWorked);
		        }
		        else
		        {
			        shiftsWorkedPerWeek.Add(key, new List<ShiftWorked>());
			        shiftsWorkedPerWeek[key].Add(shiftWorked);
		        }
	        }

	        return shiftsWorkedPerWeek;
        }

	    public ShiftWorked GetShiftWorkedOnDayByEmployee(string dayYear, string employeeId, string startTime)
	    {
		    int day = int.Parse(dayYear.Split("-")[0]);
		    int year = int.Parse(dayYear.Split("-")[1]);
		    TimeSpan startTimeSpan = TimeSpan.Parse(startTime);

		    ShiftWorked shiftWorked;
		    using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
		    {
			    shiftWorked = context.ShiftsWorked.First(s => s.Begin.Day == day && s.Begin.Year == year && s.EmployeeId == employeeId &&
			                                                  s.Begin.TimeOfDay == startTimeSpan);
		    }

		    return shiftWorked;
	    }

	    public int GetBreakMinutesByWorkedHours(double totalMinutes)
	    {
		    int firstBreakAmount = Convert.ToInt32(Math.Floor((decimal) (totalMinutes / BLConstants.MINUTES_UNTIL_FIRST_BREAK)));
		    int minutesOfBreak = BLConstants.FIRST_BREAK_MINUTES * firstBreakAmount;

		    int secondBreakAmount = Convert.ToInt32(Math.Floor((decimal) (totalMinutes / BLConstants.MINUTES_UNTIL_SECOND_BREAK)));
		    minutesOfBreak += BLConstants.SECOND_BREAK_MINUTES * secondBreakAmount;
		    return minutesOfBreak;
	    }

	    public Dictionary<string, List<ShiftPlanned>> GetShiftsPlanned(ClaimsPrincipal user)
	    {
		    List<ShiftPlanned> shiftsPlanned;
		    Dictionary<string, List<ShiftPlanned>> shiftsPlannedPerWeek = new Dictionary<string, List<ShiftPlanned>>();
		    Employee employee = GetEmployeeByUser(user);
		    using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
		    {
			    shiftsPlanned = context.ShiftsPlanned
				    .Where(s => s.EmployeeId == employee.Id)
				    .Where(s => s.IsPublished)
				    .ToList();
			    context.Dispose();
		    }

		    foreach (ShiftPlanned shiftPlanned in shiftsPlanned)
		    {
			    string key = "";
			    Calendar cal = CultureInfo.CurrentCulture.Calendar;
			    int week = cal.GetWeekOfYear(shiftPlanned.Begin, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
			    if (shiftPlanned.Begin.Year != DateTime.Now.Year)
			    {
				    key = $"{week.ToString()} - {shiftPlanned.Begin.Year}";
			    }
			    else
			    {
				    key = week.ToString();
			    }

			    if (shiftsPlannedPerWeek.ContainsKey(key))
			    {
				    shiftsPlannedPerWeek[key].Add(shiftPlanned);
			    }
			    else
			    {
				    shiftsPlannedPerWeek.Add(key, new List<ShiftPlanned>());
				    shiftsPlannedPerWeek[key].Add(shiftPlanned);
			    }
		    }

		    return shiftsPlannedPerWeek;
	    }

	    public List<string> GetWeeksWithShiftsPlanned(Dictionary<string, List<ShiftPlanned>> shiftsPlanned)
	    {
		    return shiftsPlanned.Keys.ToList();
	    }
    }
}
