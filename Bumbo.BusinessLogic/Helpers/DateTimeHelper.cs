using System;

namespace Bumbo.BusinessLogic.Helpers
{
	public static class DateTimeHelper
	{
		public static DateTime CreateDateFromTime(int y, int m, int d, DateTime t)
		{
			return new DateTime(y, m, d, t.Hour, t.Minute, 0);
		}

		public static DateTime StringToDateTime(string dateTime)
		{
			DateTime date;
			if (!DateTime.TryParse(dateTime, out date))
			{
				return new DateTime();
			}
			return date;
		}

		public static DateTime FirstDayInWeek(this DateTime dt)
		{
			while (dt.DayOfWeek != System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.FirstDayOfWeek)
				dt = dt.AddDays(-1);
			return dt;
		}

		public static DateTime ChangeTime(DateTime dateTime, int hours, int minutes, int seconds)
		{
			return new DateTime(
				dateTime.Year,
				dateTime.Month,
				dateTime.Day,
				hours,
				minutes,
				seconds,
				0,
				dateTime.Kind);
		}
	}
}
