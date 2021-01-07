using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.BusinessLogic.Helpers
{
	public static class Roles
	{
		public const string MANAGER = DataAccess.Helpers.Roles.MANAGER;
		public const string EMPLOYEE = DataAccess.Helpers.Roles.EMPLOYEE;

		public static string[] All = { MANAGER, EMPLOYEE };
	}
}
