using System;
using System.Collections.Generic;
using System.Globalization;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
    public class ShiftPlannedLogic
    {
        public List<int> GetWeeks(List<ShiftPlanned> shiftPlanned)
        {
            List<int> weeks = new List<int>();
            foreach (ShiftPlanned time in shiftPlanned)
            {
                DayOfWeek dayOfWeek = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time.Begin);
                DateTime tempTime = time.Begin;
                if (dayOfWeek >= DayOfWeek.Monday && dayOfWeek <= DayOfWeek.Wednesday)
                {
                    tempTime = tempTime.AddDays(3);
                }

                int weekNumber = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(tempTime, CalendarWeekRule.FirstFourDayWeek,
                    DayOfWeek.Monday);
                if (!weeks.Contains(weekNumber))
                {
                    weeks.Add(weekNumber);
                }
            }

            return weeks;
        }
    }
}