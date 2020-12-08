using Bumbo.BusinessLogic;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels.Availabilities
{
	public class DailyAvailabilitiesViewModel
	{
		public CalendarViewModel CalendarViewModel;

		public List<AvailabilityViewModel> DayAvailabilities { get; set; }
		public List<SchoolScheduleViewModel> DaySchoolSchedules { get; set; }
		public string EmployeeId { get; set; }
		public DateTime Date { get; set; }
		public string DateString { get; set; }

		public void populate()
		{
			DateString = Date.ToString("ddd dd MMMM", CultureInfo.CreateSpecificCulture("nl-NL"));
			DayAvailabilities = new List<AvailabilityViewModel>();
			DaySchoolSchedules = new List<SchoolScheduleViewModel>();
			CalendarViewModel = new CalendarViewModel();
			CalendarViewModel.Year = Date.Year;
			CalendarViewModel.PreviousDay = Date.AddDays(-1).Ticks;
			CalendarViewModel.PreviousWeek = Date.AddDays(-7).Ticks;
			CalendarViewModel.NextDay = Date.AddDays(1).Ticks;
			CalendarViewModel.NextWeek = Date.AddDays(7).Ticks;
		}

		public void FillAvailabilitiesAndSchoolSchedules(List<DateTime> availabilitiesStart, List<DateTime> availabilitiesEnd, List<DateTime> schoolSchedulesStart, List<DateTime> schoolSchedulesEnd)
		{
			for (int i = 0; i < availabilitiesStart.Count; i++)
			{
				DayAvailabilities.Add(new AvailabilityViewModel()
				{
					EmployeeId = this.EmployeeId,
					Start = availabilitiesStart[i],
					End = availabilitiesEnd[i],
					Repeat = 1
				});
				DayAvailabilities[i].SetDateString();
			}
			for (int i = 0; i < schoolSchedulesStart.Count; i++)
			{
				DaySchoolSchedules.Add(new SchoolScheduleViewModel()
				{
					EmployeeId = this.EmployeeId,
					Start = schoolSchedulesStart[i],
					End = schoolSchedulesEnd[i],
					Repeat = 1
				});
				DaySchoolSchedules[i].SetDateString();
			}
		}
	}
}
