using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw
{
	internal class GLLHelper
	{
		public const int YOUNGER_MINOR_LIMIT = 16;
		public const int ADULT_AGE = 18;

		private readonly CalendarLogic _calendar = new CalendarLogic();

		#region Age Checks
		public bool IsYoungerMinor(Employee employee)
		{
			return _calendar.GetAgeInYears(employee.Birthdate) < YOUNGER_MINOR_LIMIT;
		}

		public bool IsOlderMinor(Employee employee)
		{
			int age = _calendar.GetAgeInYears(employee.Birthdate);
			return age >= YOUNGER_MINOR_LIMIT && age < ADULT_AGE;
		}

		public bool IsAdult(Employee employee)
		{
			return _calendar.GetAgeInYears(employee.Birthdate) >= ADULT_AGE;
		}
		#endregion
	}
}
