using System;
using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
    public interface IShiftPlannedRepository : IRepository<ShiftPlanned>
    {
        List<ShiftPlanned> GetShiftPlannedFromToday();

        List<ShiftPlanned> GetShiftsForDay(DateTime dateTime);

        ShiftPlanned GetLatestShiftPlanned();
    }
}