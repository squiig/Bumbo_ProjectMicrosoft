using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.BusinessLogic.Legal.GeneralLaborLaw;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;

namespace Bumbo.BusinessLogic
{
	public class ShiftPlannedLogic : ShiftLogic
	{
		private readonly ShiftPlannedDataAccess _shiftPlannedDataAccess;
		private readonly EmployeeDataAccess _employeeDataAccess;

		public ShiftPlannedLogic()
		{
			_employeeDataAccess = new EmployeeDataAccess();
			_shiftPlannedDataAccess = new ShiftPlannedDataAccess();
		}

		public List<ShiftPlanned> GetShiftsPlannedFromToday(IdentityUser identityUser)
		{
			Employee employee = _employeeDataAccess.GetEmployeeByUserId(identityUser.Id);

			DateTime time = DateTime.Today;
			int minDays = 1 - (int) time.DayOfWeek;
			return _shiftPlannedDataAccess.GetShiftsPlannedSince(time.AddDays(minDays), employee.BranchId);
		}

		public List<ShiftPlanned> GetShiftsForDay(DateTime dateTime)
		{
			GLLContract gllContract = new GLLContract();
			List<ShiftPlanned> shiftPlanned = _shiftPlannedDataAccess.GetShiftsForDay(dateTime);
			foreach (ShiftPlanned shift in shiftPlanned)
			{
				shift.Pause = gllContract.CalculteShiftPause(shift);
			}


			return shiftPlanned;
		}

		public ShiftPlanned GetLatestShiftPlanned()
		{
			return _shiftPlannedDataAccess.GetLatestShiftPlanned();
		}

		public bool CreateShiftForNewWeek(string employeeId)
		{
			ShiftPlanned latestShiftPlanned = GetLatestShiftPlanned();

			if (latestShiftPlanned == null)
			{
				ShiftPlanned shift = new ShiftPlanned
				{
					Begin = DateTime.Today.FirstDayInWeek(),
					End = DateTime.Today.FirstDayInWeek(),
					EmployeeId = employeeId,
					DepartmentName = Departments.FRESH,
					IsPublished = false
				};

				return _shiftPlannedDataAccess.CreateNewShiftForNewWeek(shift, 0);
			}

			int day = (int) latestShiftPlanned.Begin.DayOfWeek;
			int plusDays = 8 - day;
			if (day == 0)
			{
				plusDays = 1;
			}

			return _shiftPlannedDataAccess.CreateNewShiftForNewWeek(latestShiftPlanned, plusDays);
		}

		//TODO: make this generic
		public List<string> GetWeeksAndYear(List<ShiftPlanned> shiftPlanned)
		{
			List<string> weeks = new List<string>();
			foreach (ShiftPlanned time in shiftPlanned)
			{
				DayOfWeek dayOfWeek = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time.Begin);
				DateTime tempTime = time.Begin;
				int year = time.Begin.Year;
				if (dayOfWeek >= DayOfWeek.Monday && dayOfWeek <= DayOfWeek.Wednesday)
				{
					tempTime = tempTime.AddDays(3);
				}

				int weekNumber = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(tempTime,
					CalendarWeekRule.FirstFourDayWeek,
					DayOfWeek.Monday);

				StringBuilder temp = new StringBuilder(weekNumber.ToString() + year.ToString(), 6);


				if (temp.Length == 5)
				{
					temp.Insert(0, "0");
				}

				if (!weeks.Contains(temp.ToString()))
				{
					weeks.Add(temp.ToString());
				}
			}

			//https://stackoverflow.com/questions/11154673/get-the-correct-week-number-of-a-given-date
			return weeks;
		}

		public bool CreateShift(ShiftPlanned shift, DateTime dateTime)
		{
			DateTime startTime =
				DateTimeHelper.CreateDateFromTime(dateTime.Year, dateTime.Month, dateTime.Day, shift.BeginTime);
			DateTime endTime =
				DateTimeHelper.CreateDateFromTime(dateTime.Year, dateTime.Month, dateTime.Day, shift.EndTime);

			if (endTime.TimeOfDay < startTime.TimeOfDay)
			{
				return false;
			}

			ShiftPlanned dayShift = _shiftPlannedDataAccess.GetShiftsForDay(dateTime).FirstOrDefault();
			if (dayShift?.IsPublished ?? false)
			{
				shift.IsPublished = true;
			}

			shift.Begin = startTime;
			shift.End = endTime;
			shift.EmployeeId = shift.Employee.Id;
			shift.Employee = null;
			return _shiftPlannedDataAccess.CreateShiftPlanned(shift);
		}

		public bool EditShift(ShiftPlanned oldShift, DateTime newBegin, DateTime newEnd, string newDepartment)
		{
			DateTime newBeginTime = DateTimeHelper.CreateDateFromTime(oldShift.Begin.Year, oldShift.Begin.Month,
				oldShift.Begin.Day, newBegin);
			DateTime newEndTime = DateTimeHelper.CreateDateFromTime(oldShift.Begin.Year, oldShift.Begin.Month,
				oldShift.Begin.Day, newEnd);
			if (newEndTime.TimeOfDay < newBeginTime.TimeOfDay)
			{
				return false;
			}

			return _shiftPlannedDataAccess.EditShiftPlanned(oldShift, newBeginTime, newEndTime, newDepartment);
		}

		public bool DeleteShift(ShiftPlanned shiftPlanned)
		{
			return _shiftPlannedDataAccess.DeleteShiftPlanned(shiftPlanned);
		}

		public bool PublishWeek(in DateTime day)
		{
			for (int i = 0; i < 6; i++)
			{
				List<ShiftPlanned> shifts = this.GetShiftsForDay(day.AddDays(i));
				foreach (ShiftPlanned shift in shifts)
				{
					if (_shiftPlannedDataAccess.PublishShift(shift) == false)
					{
						return false;
					}
				}
			}

			return true;
		}

		public void RemoveEmptyDate(List<ShiftPlanned> plannedShifts)
		{
			foreach (ShiftPlanned plannedShift in plannedShifts.ToList())
			{
				if (plannedShift.Begin.TimeOfDay.Equals(plannedShift.End.TimeOfDay))
				{
					plannedShifts.Remove(plannedShift);
				}
			}

		}


	}
}
