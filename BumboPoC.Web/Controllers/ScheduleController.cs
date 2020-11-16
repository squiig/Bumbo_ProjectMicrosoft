using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
    public class ScheduleController : Controller
    {
        private UnitOfWork _unitOfWork;
        private ShiftPlannedLogic _shiftPlannedLogic;

        public ScheduleController()
        {
            _unitOfWork = new UnitOfWork(new ContextFactory().CreateDbContext(null));
            _shiftPlannedLogic = new ShiftPlannedLogic();
        }

        [Route("/rooster")]
        public IActionResult Index()
        {
            List<ShiftPlanned> shiftPlanned = _unitOfWork.ShiftPlanned.GetShiftPlannedFromToday();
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
            DateTime day = _shiftPlannedLogic.GetDateTimeFromWeekNumber(weekNum, year);
            day = day.AddDays(dayNum);
            List<Norm> norms = _unitOfWork.Norms.GetAllGeneral();
            List<ShiftPlanned> shiftsForToday = _unitOfWork.ShiftPlanned.GetShiftsForDay(day);
            ScheduleDetailsViewModel scheduleDetailsViewModel = new ScheduleDetailsViewModel
            {
                Day = day,
                Norms = norms,
                PlannedShifts = shiftsForToday,
                CurrentDay = dayNum,
                Week = weekNum,
                Year = year,
                NextDay = dayNum + 1,
                PrevDay = dayNum - 1
            };

            return View(scheduleDetailsViewModel);
        }

        [HttpPost]
        [Route("/rooster/create")]
        public IActionResult Create()
        {
            ShiftPlanned latestShiftPlanned = _unitOfWork.ShiftPlanned.GetLatestShiftPlanned();
            int day = (int) latestShiftPlanned.Begin.DayOfWeek;
            int plusDays = 8 - day;

            if (day == 0)
            {
                plusDays = 1;
            }
            
            //TODO: This code does not belong here, waiting for repository to refactor.
            ShiftPlanned shiftPlanned = new ShiftPlanned();
            shiftPlanned.Begin = latestShiftPlanned.Begin.AddDays(plusDays);
            shiftPlanned.End = latestShiftPlanned.End.AddDays(plusDays);
            shiftPlanned.DepartmentName = latestShiftPlanned.Department.Name;
            shiftPlanned.EmployeeId = latestShiftPlanned.EmployeeId;

            _unitOfWork.ShiftPlanned.Add(shiftPlanned);
            _unitOfWork.Execute();
            
            return Redirect("/rooster");
        }
    }
}