using System;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.VisualBasic;
using NUnit.Framework;

namespace BumboTests
{
	[TestFixture]
	public class ScheduleTest
	{
		private ShiftPlanned _newShiftPlannedhift;
		private DayOfWeek _actualDay;


		[SetUp]
		public void SetUp()
		{
			_actualDay = DateTimeHelper.FirstDayInWeek(DateTime.Today).DayOfWeek;
		}

		[Test]
		public void CreateShiftNoShiftsExists()
		{
			string employeeId = "2209e0db-ac61-49eb-81c5-7b9a0c680730";

			_newShiftPlannedhift = new ShiftPlanned
			{
				Begin = DateTimeHelper.FirstDayInWeek(DateTime.Today),
				End = DateTimeHelper.FirstDayInWeek(DateTime.Today),
				EmployeeId = employeeId,
				DepartmentName = "vers",
				IsPublished = false
			};

			Assert.AreEqual(_newShiftPlannedhift.Begin.DayOfWeek, DayOfWeek.Monday);
			Assert.AreEqual(_newShiftPlannedhift.End.DayOfWeek, DayOfWeek.Monday);
		}

		[Test]
		public void FirstDayInTheWeek()
		{
			DayOfWeek dayOfWeek = DayOfWeek.Monday;

			Assert.AreEqual(dayOfWeek, _actualDay);
			Assert.AreNotEqual(DayOfWeek.Friday, _actualDay);
		}


		[TearDown]
		public void EndTest()
		{
			_newShiftPlannedhift = null;
		}
	}
}
