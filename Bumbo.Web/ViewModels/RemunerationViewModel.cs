using System.Collections.Generic;
using System.Linq;
using Bumbo.BusinessLogic.Models;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class RemunerationViewModel : ShiftsWorkedViewModel
	{
		public Dictionary<string, List<ShiftPlanned>> ShiftsPlanned { get; set; }
		public List<ShiftWorkedHourlySurcharge> ShiftWorkedHourlySurcharges { get; set; }
		public int EmployeePlannedFresh { get; set; }
		public double PlannedHoursFresh { get; set; }

		public int EmployeePlannedStocking { get; set; }
		public double PlannedHoursStocking { get; set; }

		public int EmployeePlannedCashier { get; set; }
		public double PlannedHoursCashier { get; set; }

		//Worked
		public int EmployeeWorkedFresh { get; set; }
		public double WorkedHoursFresh { get; set; }
		public int EmployeeWorkedStocking { get; set; }
		public double WorkedHoursStocking { get; set; }
		public int EmployeeWorkedCashier { get; set; }
		public double WorkedHoursCashier { get; set; }
		public double PlannedHoursTotal { get; set; }
		public int EmployeePlannedTotal { get; set; }
		public double WorkedHoursTotal { get; set; }
		public int EmployeeWorkedTotal { get; set; }

		public double TotalOvertimeHours { get; set; } = 0;
		public double TotalOvertimeHoursFresh { get; set; } = 0;
		public double TotalOvertimeHoursStocking { get; set; } = 0;
		public double TotalOvertimeHoursCashier { get; set; } = 0;

		public void CalculateValues()
		{
			CalculatePlannedTotalEmployees();
			CalculatePlannedTotalHours();
			CalculateWorkedTotalEmployees();
			CalculateWorkedTotalHours();
			CalculateTotalTotalEmployees();
			CalculateTotalTotalHours();
			CalculateDepartmentOvertime("vers");
			CalculateDepartmentOvertime("kassa");
			CalculateDepartmentOvertime("vakkenvullen");
			CalculateTotalOvertime();
		}

		private void CalculateTotalOvertime()
		{
			TotalOvertimeHours = TotalOvertimeHoursCashier + TotalOvertimeHoursFresh + TotalOvertimeHoursStocking;
		}

		private void CalculateDepartmentOvertime(string department)
		{
			foreach (ShiftPlanned shiftPlanned in ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == department))
			{
				foreach (ShiftWorked shiftWorked in ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == department))
				{
					if (shiftPlanned.Begin.Date == shiftWorked.Begin.Date &&
					    shiftPlanned.EmployeeId == shiftWorked.EmployeeId)
					{
						double overtime = (shiftWorked.End - shiftWorked.Begin).TotalHours -
						                  (shiftPlanned.End - shiftWorked.Begin).TotalHours;
						if (overtime > 0)
						{
							if (department == "vers")
							{
								TotalOvertimeHoursFresh += overtime;
							}
							else if (department == "kassa")
							{
								TotalOvertimeHoursCashier += overtime;
							}
							else if (department == "vakkenvullen")
							{
								TotalOvertimeHoursStocking += overtime;
							}
						}
					}
				}
			}
		}

		private void CalculateTotalTotalHours()
		{
			WorkedHoursTotal = WorkedHoursCashier + WorkedHoursFresh + WorkedHoursStocking;
			PlannedHoursTotal = PlannedHoursCashier + PlannedHoursFresh + PlannedHoursStocking;
		}

		private void CalculateTotalTotalEmployees()
		{
			EmployeePlannedTotal = EmployeePlannedStocking + EmployeePlannedFresh + EmployeePlannedCashier;
			EmployeeWorkedTotal = EmployeeWorkedCashier + EmployeeWorkedFresh + EmployeeWorkedStocking;
		}

		private void CalculateWorkedTotalHours()
		{
			WorkedHoursFresh = ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vers").Sum(s => (s.End - s.Begin).TotalHours);
			WorkedHoursCashier = ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == "kassa").Sum(s => (s.End - s.Begin).TotalHours);
			WorkedHoursStocking = ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vakkenvullen").Sum(s => (s.End - s.Begin).TotalHours);
		}

		private void CalculateWorkedTotalEmployees()
		{
			EmployeeWorkedFresh = ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vers").Select(s => s.EmployeeId).Distinct().Count();
			EmployeeWorkedStocking = ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vakkenvullen").Select(s => s.EmployeeId).Distinct().Count();
			EmployeeWorkedCashier = ShiftsWorked[ShowShiftsOfWeek].Where(s => s.DepartmentName == "kassa").Select(s => s.EmployeeId).Distinct().Count();
		}

		private void CalculatePlannedTotalHours()
		{
			PlannedHoursFresh = ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vers").Sum(s => (s.End - s.Begin).TotalHours);
			PlannedHoursCashier = ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == "kassa").Sum(s => (s.End - s.Begin).TotalHours);
			PlannedHoursStocking = ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vakkenvullen").Sum(s => (s.End - s.Begin).TotalHours);
		}

		private void CalculatePlannedTotalEmployees()
		{
			EmployeePlannedFresh = ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vers").Select(s => s.EmployeeId).Distinct().Count();
			EmployeePlannedStocking = ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == "vakkenvullen").Select(s => s.EmployeeId).Distinct().Count();
			EmployeePlannedCashier = ShiftsPlanned[ShowShiftsOfWeek].Where(s => s.DepartmentName == "kassa").Select(s => s.EmployeeId).Distinct().Count();
		}
	}
}
