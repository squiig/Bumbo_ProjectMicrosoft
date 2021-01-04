using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
	public class WorkedHoursDataAccess
	{
		public List<ShiftWorked> GetShiftsWorkedToCheck(int employeeBranchId)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				return context.ShiftsWorked
					.Where(s => s.IsApproved == false)
					.OrderBy(s => s.Begin)
					.ToList();
			}
		}

		public List<ShiftWorked> GetShiftsWorkedForDay(DateTime currentDay)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				return context.ShiftsWorked
					.Where(s => s.Begin.Date == currentDay.Date)
					.Include(s => s.Employee)
					.ThenInclude(s => s.Departments)
					.ToList();
			}
		}

	}
}
