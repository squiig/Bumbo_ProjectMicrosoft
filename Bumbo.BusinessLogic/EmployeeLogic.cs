using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
    public class EmployeeLogic
    {
	    private readonly ShiftPlannedLogic _shiftPlannedLogic;
	    private readonly UserManager<IdentityUser> _userManager;
	    private readonly CalendarLogic _calendarLogic;
        
	    public EmployeeLogic(UserManager<IdentityUser> userManager)
	    {
		    _shiftPlannedLogic = new ShiftPlannedLogic();
		    _userManager = userManager;
		    _calendarLogic = new CalendarLogic();
	    }

	    public Employee GetEmployee(string id)
		{
			Employee employee;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees.Find(id);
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
		        int week = _calendarLogic.GetWeekOfYear(shiftWorked.Begin);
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
    }
}
