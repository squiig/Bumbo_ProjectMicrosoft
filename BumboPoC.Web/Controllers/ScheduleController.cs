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
            #region testData

            //TODO: CHANGE TESTDATA WITH REALDATA
            // List<ShiftPlanned> shiftPlanned = _unitOfWork.ShiftPlanned.GetShiftPlannedFromToday();
            List<ShiftPlanned> shiftPlanned = new List<ShiftPlanned>
            {
                new ShiftPlanned {Begin = DateTime.Now},
                new ShiftPlanned {Begin = DateTime.Now},
                new ShiftPlanned {Begin = DateTime.Parse("Nov 30 2020")},
                new ShiftPlanned {Begin = DateTime.Parse("Nov 20 2020")},
                new ShiftPlanned {Begin = DateTime.Parse("Jan 5 2021")},
            };

            #endregion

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