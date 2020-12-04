using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
	public class ShiftPlannedDataAccess : DataAccess
	{
		public bool CreateShiftPlanned(ShiftPlanned shiftPlanned)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.ShiftsPlanned.Add(shiftPlanned);
				return SaveDbChanges(context);
			}
		}

		public List<ShiftPlanned> GetShiftsPlannedSince(DateTime time, int branchId)
		{
			List<ShiftPlanned> shiftsPlanned;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				shiftsPlanned = context.ShiftsPlanned
					.Where(s =>
						s.Begin >= time &&
						s.Employee.BranchId == branchId)
					.OrderBy(s => s.Begin)
					.ToList();
			}

			return shiftsPlanned;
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

		public bool CreateNewShiftForNewWeek(ShiftPlanned latestShiftPlanned, int plusDays)
		{
			ShiftPlanned shiftPlanned = new ShiftPlanned();
			shiftPlanned.Begin = latestShiftPlanned.Begin.AddDays(plusDays);
			shiftPlanned.End = latestShiftPlanned.End.AddDays(plusDays);
			shiftPlanned.DepartmentName = latestShiftPlanned.DepartmentName;
			shiftPlanned.EmployeeId = latestShiftPlanned.EmployeeId;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.ShiftsPlanned.Add(shiftPlanned);
				return SaveDbChanges(context);
			}
		}

		public bool EditShiftPlanned(ShiftPlanned oldShift, in DateTime newBegin, in DateTime newEnd,
			string newDepartment)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				ShiftPlanned shift = context.ShiftsPlanned.First(x => x == oldShift);
				context.Remove(shift);
				if (!SaveDbChanges(context)) return false;
				if (!shift.DepartmentName.Equals(newDepartment))
				{
					shift.DepartmentName = newDepartment;
				}

				shift.Begin = newBegin;
				shift.End = newEnd;
				context.Add(shift);
				return SaveDbChanges(context);
			}
		}

		public bool DeleteShiftPlanned(ShiftPlanned shiftPlanned)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.Remove(shiftPlanned);
				return SaveDbChanges(context);
			}
		}

		public bool PublishShift(ShiftPlanned shift)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				shift.IsPublished = true;
				context.Update(shift);
				return SaveDbChanges(context);
			}
		}
	}
}
