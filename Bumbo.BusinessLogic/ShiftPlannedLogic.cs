using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.BusinessLogic
{
    public class ShiftPlannedLogic
    {
        public List<ShiftPlanned> GetShiftPlannedFromToday()
        {
            DateTime time = DateTime.Today;
            int minDays = 1 - (int) time.DayOfWeek;
            time.AddDays(minDays);
            List<ShiftPlanned> shiftPlanned;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                shiftPlanned = context.ShiftsPlanned
                    .Where(s => s.Begin >= time)
                    .OrderBy(s => s.Begin)
                    .ToList();
            }

            return shiftPlanned;
        }

        public List<ShiftPlanned> GetShiftsForDay(DateTime dateTime)
        {
            List<ShiftPlanned> shiftPlanned;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                shiftPlanned = context.ShiftsPlanned
                    .Where(s => s.Begin.Date == dateTime.Date)
                    .Include(s => s.Employee)
                    .ThenInclude(s => s.Departments)
                    .ToList();
            }

            return shiftPlanned;
        }

        public ShiftPlanned GetLatestShiftPlanned()
        {
            ShiftPlanned shiftPlanned;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                shiftPlanned = context.ShiftsPlanned
                    .OrderByDescending(x => x.Begin)
                    .Include(x => x.Department)
                    .FirstOrDefault();
            }

            return shiftPlanned;
        }

        public void CreateShiftForNewWeek()
        {
            ShiftPlanned latestShiftPlanned = GetLatestShiftPlanned();
            int day = (int) latestShiftPlanned.Begin.DayOfWeek;
            int plusDays = 8 - day;

            if (day == 0)
            {
                plusDays = 1;
            }

            ShiftPlanned shiftPlanned = new ShiftPlanned();
            shiftPlanned.Begin = latestShiftPlanned.Begin.AddDays(plusDays);
            shiftPlanned.End = latestShiftPlanned.End.AddDays(plusDays);
            shiftPlanned.DepartmentName = latestShiftPlanned.Department.Name;
            shiftPlanned.EmployeeId = latestShiftPlanned.EmployeeId;

            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                context.ShiftsPlanned.Add(shiftPlanned);
                context.SaveChanges();
            }
        }

        public List<string> GetWeeksAndYear(List<ShiftPlanned> shiftPlanned)
        {
            List<string> weeks = new List<string>();
            foreach (ShiftPlanned time in shiftPlanned)
            {
                DayOfWeek dayOfWeek = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time.Begin);
                DateTime tempTime = time.Begin;
                int year = time.Begin.Year;
                if (dayOfWeek >= DayOfWeek.Monday && dayOfWeek <= DayOfWeek.Wednesday)
                {
                    tempTime = tempTime.AddDays(3);
                }

                int weekNumber = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(tempTime,
                    CalendarWeekRule.FirstFourDayWeek,
                    DayOfWeek.Monday);

                StringBuilder temp = new StringBuilder(weekNumber.ToString() + year.ToString(), 6);


                if (temp.Length == 5)
                {
                    temp.Insert(0, "0");
                }

                if (!weeks.Contains(temp.ToString()))
                {
                    weeks.Add(temp.ToString());
                }
            }

            //https://stackoverflow.com/questions/11154673/get-the-correct-week-number-of-a-given-date
            return weeks;
        }

        public DateTime GetDateTimeFromWeekNumber(int weekNumber, int year)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;

            // Use first Thursday in January to get first week of the year as
            // it will never be in Week 52/53
            DateTime firstThursday = jan1.AddDays(daysOffset);
            var cal = CultureInfo.CurrentCulture.Calendar;
            int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            var weekNum = weekNumber;
            // As we're adding days to a date in Week 1,
            // we need to subtract 1 in order to get the right date for week #1
            if (firstWeek == 1)
            {
                weekNum -= 1;
            }

            // Using the first Thursday as starting week ensures that we are starting in the right year
            // then we add number of weeks multiplied with days
            var result = firstThursday.AddDays(weekNum * 7);

            // Subtract 3 days from Thursday to get Monday, which is the first weekday in ISO8601
            return result.AddDays(-3);
        }
    }
}