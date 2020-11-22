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
	}
}
