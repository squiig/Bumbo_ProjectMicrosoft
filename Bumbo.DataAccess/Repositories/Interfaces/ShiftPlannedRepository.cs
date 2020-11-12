using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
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
                .Where(s => s.Begin >= DateTime.Now)
                .OrderBy(s => s.Begin)
                .ToList();
        }
    }
}