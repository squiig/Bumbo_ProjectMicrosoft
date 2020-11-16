using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Repositories
{
    public class ShiftPlannedRepository : EFCoreRepository<ShiftPlanned>, IShiftPlannedRepository
    {
        private ApplicationDbContext BumboContext { get; }

        public ShiftPlannedRepository(ApplicationDbContext ctx) : base(ctx)
        {
            BumboContext = ctx;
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