using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
    public class ShiftPlannedDataAccess
    {

	    //TODO: Database error handling
	    //TODO: fetch shifts from user specific branch

        public void CreateShiftPlanned(ShiftPlanned shiftPlanned)
        {
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                context.ShiftsPlanned.Add(shiftPlanned);
                context.SaveChanges();
            }
        }

        public List<ShiftPlanned> GetShiftPlannedFromToday(DateTime time)
        {
            List<ShiftPlanned> shiftPlanned;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                shiftPlanned = context.ShiftsPlanned
                    .Where(s => s.Begin >= time)
                    .OrderBy(s => s.Begin)
                    .ToList();
            }

            return shiftPlanned;
        }

        public List<ShiftPlanned> GetShiftsForDay(DateTime dateTime)
        {
            List<ShiftPlanned> shiftPlanned;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                shiftPlanned = context.ShiftsPlanned
                    .Where(s => s.Begin.Date == dateTime.Date)
                    .Include(s => s.Employee)
                    .ThenInclude(s => s.Departments)
                    .ToList();
            }

            return shiftPlanned;
        }

        public ShiftPlanned GetLatestShiftPlanned()
        {
            ShiftPlanned shiftPlanned;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                shiftPlanned = context.ShiftsPlanned
                    .OrderByDescending(x => x.Begin)
                    .Include(x => x.Department)
                    .FirstOrDefault();
            }

            return shiftPlanned;
        }

        public void CreateNewShiftForNewWeek(ShiftPlanned latestShiftPlanned, int plusDays)
        {
            ShiftPlanned shiftPlanned = new ShiftPlanned();
            shiftPlanned.Begin = latestShiftPlanned.Begin.AddDays(plusDays);
            shiftPlanned.End = latestShiftPlanned.End.AddDays(plusDays);
            shiftPlanned.DepartmentName = latestShiftPlanned.Department.Name;
            shiftPlanned.EmployeeId = latestShiftPlanned.EmployeeId;

            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                context.ShiftsPlanned.Add(shiftPlanned);
                context.SaveChanges();
            }
        }

        public void EditShiftPlanned(ShiftPlanned oldShift, in DateTime newBegin, in DateTime newEnd)
        {
	        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
	        {
		        ShiftPlanned shift = context.ShiftsPlanned.First(x => x == oldShift);
		        context.Remove(shift);
                context.SaveChanges();
		        shift.Begin = newBegin;
		        shift.End = newEnd;
		        context.Add(shift);
		        context.SaveChanges();
	        }
        }

        public void DeleteShiftPlanned(ShiftPlanned shiftPlanned)
        {
	        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
	        {
		        context.Remove(shiftPlanned);
		        context.SaveChanges();
	        }
        }

        public void PublishShift(ShiftPlanned shift)
        {
	        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
	        {
		        shift.IsPublished = true;
		        context.Update(shift);
		        context.SaveChanges();
	        }
        }
    }
}
