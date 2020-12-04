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

	    public EmployeeLogic()
	    {
		    _shiftPlannedLogic = new ShiftPlannedLogic();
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
}
