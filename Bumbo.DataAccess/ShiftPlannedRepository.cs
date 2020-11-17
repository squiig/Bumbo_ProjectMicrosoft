using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
    public class ShiftPlannedRepository
    {
        private ApplicationDbContext BumboContext { get; }

        public ShiftPlannedRepository()
        {
            BumboContext = new ContextFactory().CreateDbContext(null);
        }

        public List<ShiftPlanned> GetShiftPlannedFromToday()
        {
            DateTime time = DateTime.Today;
            int minDays = 1 - (int)time.DayOfWeek;
            time.AddDays(minDays);
            
            return BumboContext.ShiftsPlanned
                .Where(s => s.Begin >= time)
                .OrderBy(s => s.Begin)
                .ToList();
        }

        public List<ShiftPlanned> GetShiftsForDay(DateTime dateTime)
        {
            return BumboContext.ShiftsPlanned
                .Where(s => s.Begin.Date == dateTime.Date)
                .Include(s => s.Employee)
                .ThenInclude(s => s.Departments)
                .ToList();
        }

        public ShiftPlanned GetLatestShiftPlanned()
        {
            return BumboContext.ShiftsPlanned.OrderByDescending(x => x.Begin).Include(x => x.Department).FirstOrDefault();
        }
    }
}