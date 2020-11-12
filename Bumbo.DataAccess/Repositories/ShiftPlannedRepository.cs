using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;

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
            return BumboContext.ShiftsPlanned
                .Where(s => s.Begin >= DateTime.Today)
                .OrderBy(s => s.Begin)
                .ToList();
        }

        public List<ShiftPlanned> GetShiftsForDay(DateTime dateTime)
        {
            return BumboContext.ShiftsPlanned
                .Where(s => s.Begin == dateTime)
                .ToList();
        }
    }
}