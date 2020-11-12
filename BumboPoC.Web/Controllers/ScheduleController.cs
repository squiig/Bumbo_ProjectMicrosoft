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

        public IActionResult Index()
        {
            //TODO: CHANGE TESTDATA WITH REALDATA
            // List<ShiftPlanned> shiftPlanned = _unitOfWork.ShiftPlanned.GetShiftPlannedFromToday();
            #region testData
            List<ShiftPlanned> shiftPlanned = new List<ShiftPlanned>
            {
                new ShiftPlanned{ Begin = DateTime.Parse("Nov 30 2020")},
                new ShiftPlanned{ Begin = DateTime.Parse("Nov 20 2020")},
                new ShiftPlanned{ Begin = DateTime.Now},
                new ShiftPlanned{ Begin = DateTime.Now},
            };
            #endregion

            ScheduleViewModel scheduleViewModel = new ScheduleViewModel {
                Weeks = _shiftPlannedLogic.GetWeeks(shiftPlanned)
            };
            scheduleViewModel.Weeks.Sort();
            
            
            return View(scheduleViewModel);
        }
    }
}