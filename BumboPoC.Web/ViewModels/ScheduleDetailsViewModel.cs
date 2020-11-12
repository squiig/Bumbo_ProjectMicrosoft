using System;
using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
    public class ScheduleDetailsViewModel
    {
        public List<Norm> Norms { get; set; }
        public DateTime Day { get; set; }
        public List<ShiftPlanned> PlannedShifts { get; set; }
        public int CurrentDay { get; set; }
        public int Week { get; set; }
        public int Year { get; set; }
        public int PrevDay { get; set; }
        public int NextDay { get; set; }
    }
}