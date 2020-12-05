using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Bumbo.BusinessLogic
{
	public class CalendarLogic
	{
		public DateTime GetFirstDayOfWeek(int weekNumber, int year)
		{
			DateTime jan1 = new DateTime(year, 1, 1);
			int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;

			// Use first Thursday in January to get first week of the year as
			// it will never be in Week 52/53
			DateTime firstThursday = jan1.AddDays(daysOffset);
			Calendar cal = CultureInfo.CurrentCulture.Calendar;
			int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

			int weekNum = weekNumber;
			// As we're adding days to a date in Week 1,
			// we need to subtract 1 in order to get the right date for week #1
			if (firstWeek == 1)
			{
				weekNum -= 1;
			}

			// Using the first Thursday as starting week ensures that we are starting in the right year
			// then we add number of weeks multiplied with days
			DateTime result = firstThursday.AddDays(weekNum * 7);

			// Subtract 3 days from Thursday to get Monday, which is the first weekday in ISO8601
			return result.AddDays(-3);
		}

		// This presumes that weeks start with Monday.
		// Week 1 is the 1st week of the year with a Thursday in it.
		public int GetIso8601WeekOfYear(DateTime time)
		{
			// Seriously cheat.  If its Monday, Tuesday or Wednesday, then it'll 
			// be the same week# as whatever Thursday, Friday or Saturday are,
			// and we always get those right
			DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
			if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
			{
				time = time.AddDays(3);
			}

			// Return the week of our adjusted day
			return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
		}

		public List<DateTime> GetDaysOfWeek(int weekNumber, int year)
		{
			DateTime startDate = GetFirstDayOfWeek(weekNumber, year);
			DateTime endDate = startDate.AddDays(7);
			int numDays = (int)((endDate - startDate).TotalDays);
			return Enumerable.Range(0, numDays).Select(x => startDate.AddDays(x)).ToList();
		}

		public int GetAgeInYears(DateTime dateOfBirth)
		{
			DateTime today = DateTime.Today;

			// Doing it this way in attempt to avoid the shenanigans of the Gregorian calendar
			int years = today.Year - dateOfBirth.Year;
			if (today.Month >= dateOfBirth.Month && today.Day >= dateOfBirth.Day)
			{
				years++;
			}

			return years;
		}

		public List<Object> GetWeekMonthYear(DateTime time)
		{
			List<Object> weekMonthYearList = new List<object>();
			weekMonthYearList.Add(GetIso8601WeekOfYear(time));
			int month = time.Month;
			switch (month)
			{
				case 1:
					weekMonthYearList.Add("Januari");
					break;
				case 2:
					weekMonthYearList.Add("Februari");
					break;
				case 3:
					weekMonthYearList.Add("Maart");
					break;
				case 4:
					weekMonthYearList.Add("April");
					break;
				case 5:
					weekMonthYearList.Add("Mei");
					break;
				case 6:
					weekMonthYearList.Add("Juni");
					break;
				case 7:
					weekMonthYearList.Add("Juli");
					break;
				case 8:
					weekMonthYearList.Add("Augustus");
					break;
				case 9:
					weekMonthYearList.Add("September");
					break;
				case 10:
					weekMonthYearList.Add("Oktober");
					break;
				case 11:
					weekMonthYearList.Add("November");
					break;
				case 12:
					weekMonthYearList.Add("December");
					break;
				default:
					weekMonthYearList.Add("Onbekend");
					break;
			}
			weekMonthYearList.Add(time.Year);
			
			return weekMonthYearList;
		}

		public string GetDayName(int i)
		{
			switch (i)
			{
				case 0:
					return "Ma, ";
				case 1:
					return "Di, ";
				case 2:
					return "Wo, ";
				case 3:
					return "Do, ";
				case 4:
					return "Vr, ";
				case 5:
					return "Za, ";
				case 6:
					return "Zo, ";
				default:
					return "onbekend";
			}
		}

		public Dictionary<int, int> GetNextTenWeeks()
		{
			Dictionary<int, int> weeks = new Dictionary<int, int>();
			DateTime thisWeek = DateTime.Now;
			for(int i = 0; i < 10; i++)
			{
				weeks.Add(GetIso8601WeekOfYear(thisWeek), thisWeek.Year);
				thisWeek = thisWeek.AddDays(7);
			}

			return weeks;
		}
	}
}
