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

        [Route("/rooster/{weekNum}/{year}")]
        public IActionResult Details(int weekNum, int year)
        {
            DateTime day = _shiftPlannedLogic.GetDateTimeFromWeekNumber(weekNum, year);
            List<Norm> norms = _unitOfWork.Norms.GetAllGeneral();
            ScheduleDetailsViewModel scheduleDetailsViewModel = new ScheduleDetailsViewModel {Day =  day, Norms = norms};

            return View(scheduleDetailsViewModel);
        }
    }
}