using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using NUnit.Framework;

namespace BumboTests
{
	[TestFixture]
	public class CalendarTests
    {
		private CalendarLogic calendar;

		[SetUp]
		public void SetUp()
		{
			calendar = new CalendarLogic();
		}

		[Test]
		public void Week53Test()
		{
			//Arrange
			int week53 = 53;
			int year = 2020;
			DateTime december31 = new DateTime(2020, 12, 31);
			DateTime expectedDate = new DateTime(2020, 12, 28);
			List<DateTime> expectedDays = new List<DateTime>() {
				new DateTime(2020, 12, 28),
				new DateTime(2020, 12, 29),
				new DateTime(2020, 12, 30),
				new DateTime(2020, 12, 31),
				new DateTime(2021, 1, 1),
				new DateTime(2021, 1, 2),
				new DateTime(2021, 1, 3)
			};

			//Act
			DateTime dateFromWeek = calendar.GetDateTimeFromWeekNumber(week53, year);
			int weekFromDateTime = calendar.GetIso8601WeekOfYear(december31);
			List<DateTime> daysFromWeek = calendar.GetDaysOfWeek(week53, year);

			//Assert
			Assert.AreEqual(expectedDate, dateFromWeek);
			Assert.AreEqual(53, weekFromDateTime);
			Assert.AreEqual(expectedDays, daysFromWeek);
		}

		[TearDown]
		public void EndTest()
		{
			calendar = null;
		}
    }
}
