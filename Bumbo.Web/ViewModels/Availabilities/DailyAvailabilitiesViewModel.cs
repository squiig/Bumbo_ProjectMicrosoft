using Bumbo.BusinessLogic;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels.Availabilities
{
	public class DailyAvailabilitiesViewModel
	{
		public CalendarLogic CalendarLogic;
		public EmployeeAvailabilityLogic AvailabilityLogic;

		public List<AvailabilityViewModel> DayAvailabilities { get; set; }
		public List<SchoolScheduleViewModel> DaySchoolSchedules { get; set; }
		public string EmployeeId { get; set; }
		public DateTime Date { get; set; }

		public void populate(UserManager<IdentityUser> userManager)
		{
			CalendarLogic = new CalendarLogic();
			AvailabilityLogic = new EmployeeAvailabilityLogic(userManager);
			List<DateTime> availabilitiesStart = new List<DateTime>();
			List<DateTime> availabilitiesEnd = new List<DateTime>();
			List<DateTime> schoolSchedulesStart = new List<DateTime>();
			List<DateTime> schoolSchedulesEnd = new List<DateTime>();
			DayAvailabilities = new List<AvailabilityViewModel>();
			DaySchoolSchedules = new List<SchoolScheduleViewModel>();
			AvailabilityLogic.GetAvailabilitiesForDay(Date, EmployeeId, out availabilitiesStart, out availabilitiesEnd);
			AvailabilityLogic.GetSchoolScheduleForDay(Date, EmployeeId, out schoolSchedulesStart, out schoolSchedulesEnd);
			for(int i = 0; i < availabilitiesStart.Count; i++)
			{
				DayAvailabilities.Add(new AvailabilityViewModel() { EmployeeId = this.EmployeeId, Start = availabilitiesStart[i], End = availabilitiesEnd[i], Repeat = 1 });
			}
			for (int i = 0; i < schoolSchedulesStart.Count; i++)
			{
				DaySchoolSchedules.Add(new SchoolScheduleViewModel() { EmployeeId = this.EmployeeId, Start = schoolSchedulesStart[i], End = schoolSchedulesEnd[i], Repeat = 1 });
			}
		}
	}
}
