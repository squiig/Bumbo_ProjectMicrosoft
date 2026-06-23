using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
	public class ShiftWorkedLogic
	{

		private readonly ShiftWorkedDataAccess _shiftWorkedDataAccess;

		public ShiftWorkedLogic()
		{
			_shiftWorkedDataAccess = new ShiftWorkedDataAccess();
		}

		public bool EditShiftWorked(ShiftWorked shiftWorked)
		{

			ShiftWorked oldShiftWorked = new ShiftWorked
			{
				Begin = shiftWorked.Begin,
				End = shiftWorked.End,
				IsApproved = shiftWorked.IsApproved,
				EmployeeId = shiftWorked.EmployeeId,
				DepartmentName = shiftWorked.DepartmentName,
			};

			DateTime newBeginTime = DateTimeHelper.ChangeTime(
				shiftWorked.Begin,
				shiftWorked.BeginTime.Hour,
				shiftWorked.BeginTime.Minute,
				shiftWorked.BeginTime.Second
				);

			DateTime newEndTime = DateTimeHelper.ChangeTime(
				shiftWorked.End,
				shiftWorked.EndTime.Hour,
				shiftWorked.EndTime.Minute,
				shiftWorked.EndTime.Second
			);

			return _shiftWorkedDataAccess.EditShiftWorked(oldShiftWorked, newBeginTime, newEndTime);
		}

		public void LockShifts(List<ShiftWorked> shiftsWorkedForToday, string departmentName)
		{
			List<ShiftWorked> shiftsWorked =
				shiftsWorkedForToday
					.Where(x => x.DepartmentName == departmentName)
					.ToList();

			foreach (ShiftWorked shiftWorked in shiftsWorked)
			{
				_shiftWorkedDataAccess.LockShift(shiftWorked);
			}
		}
	}
}
