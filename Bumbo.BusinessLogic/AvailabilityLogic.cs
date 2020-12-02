using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
	public class AvailabilityLogic
	{
		private readonly AvailabilityDataAccess _dataAccess;
		private readonly EmployeeLogic _employeeLogic;

		public AvailabilityLogic()
		{
			_dataAccess = new AvailabilityDataAccess();
			_employeeLogic = new EmployeeLogic();
		}

		public List<Availability> GetAvailabilitiesForDay(DateTime dateTime, IdentityUser user)
		{
			int branchId = _employeeLogic.GetEmployeeByUserId(user.Id).BranchId;
			return _dataAccess.GetAvailabilitiesForDay(dateTime, branchId);
		}
	}
}
