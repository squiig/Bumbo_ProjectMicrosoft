using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess
{
	public class ShiftWorkedDataAccess : DataAccess
	{
		public bool EditShiftWorked(ShiftWorked oldShiftWorked, DateTime shiftWorkedBeginTime, DateTime shiftWorkedEndTime)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftWorked> shiftsWorked = context.ShiftsWorked.OrderBy(a => a.Begin).ToList();
				ShiftWorked shiftWorked = shiftsWorked.First(s => s.Begin == oldShiftWorked.Begin && s.End == oldShiftWorked.End && s.EmployeeId == oldShiftWorked.EmployeeId);
				context.Remove(shiftWorked);
				if (!SaveDbChanges(context)) return false;

				shiftWorked.Begin = shiftWorkedBeginTime;
				shiftWorked.End = shiftWorkedEndTime;

				context.Add(shiftWorked);
				return SaveDbChanges(context);
			}

		}

		public bool LockShift(ShiftWorked shiftWorked)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.Remove(shiftWorked);
				if (!SaveDbChanges(context)) return false;

				shiftWorked.IsApproved = true;

				context.Add(shiftWorked);
				return SaveDbChanges(context);
			}
		}
	}
}
