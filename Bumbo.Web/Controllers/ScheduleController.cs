using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
    public class ScheduleController : Controller
    {
        private ShiftPlannedLogic _shiftPlannedLogic;

        public ScheduleController()
        {
            _shiftPlannedLogic = new ShiftPlannedLogic();
        }

        [Route("/rooster")]
        public IActionResult Index()
        {
            List<ShiftPlanned> shiftPlanned = _shiftPlannedLogic.GetShiftPlannedFromToday();
            ScheduleViewModel scheduleViewModel = new ScheduleViewModel();
            scheduleViewModel.AddWeeks(_shiftPlannedLogic.GetWeeksAndYear(shiftPlanned));
            return View(scheduleViewModel);
        }

        [Route("/rooster/{weekNum}/{year}/{dayNum}")]
        public IActionResult Details(int weekNum, int year, int dayNum)
        {
            if (dayNum == 7 || dayNum > 7)
            {
                dayNum = 0;
            }
            else if (dayNum < 0)
            {
                dayNum = 6;
            }

            AvailabilityDataAcces availabilityDataAcces = new AvailabilityDataAcces();

            DateTime day = _shiftPlannedLogic.GetDateTimeFromWeekNumber(weekNum, year);
            day = day.AddDays(dayNum);
            List<ShiftPlanned> shiftsForToday = _shiftPlannedLogic.GetShiftsForDay(day);
            List<Availability> availabilities = availabilityDataAcces.GetAvailabilitiesForDay(day);
            List<ShiftPlannedViewModel> shiftPlannedViewModels = new List<ShiftPlannedViewModel>();
            foreach (ShiftPlanned shiftPlanned in shiftsForToday)
            {
	            ShiftPlannedViewModel temp = new ShiftPlannedViewModel
	            {
		            Begin = shiftPlanned.Begin,
		            End = shiftPlanned.End,
		            EmployeeId = shiftPlanned.EmployeeId,
		            DepartmentName = shiftPlanned.DepartmentName,
		            IsPublished = shiftPlanned.IsPublished,
		            Employee = shiftPlanned.Employee,
		            Department = shiftPlanned.Department
	            };
				shiftPlannedViewModels.Add(temp);
            }
            ScheduleDetailsViewModel scheduleDetailsViewModel = new ScheduleDetailsViewModel
            {
                Day = day,
                PlannedShifts = shiftsForToday,
                Availabilities = availabilities,
                CurrentDay = dayNum,
                Week = weekNum,
                Year = year,
                NextDay = dayNum + 1,
                PrevDay = dayNum - 1,
                Employees = null
            };
            scheduleDetailsViewModel.RemoveEmptyDate();
            scheduleDetailsViewModel.RemoveEmployeeAvailable();
            return View(scheduleDetailsViewModel);
        }

        [HttpPost]
        [Route("/rooster/create")]
        public IActionResult Create()
        {
            _shiftPlannedLogic.CreateShiftForNewWeek();
            return Redirect("/rooster");
        }
    }
}
