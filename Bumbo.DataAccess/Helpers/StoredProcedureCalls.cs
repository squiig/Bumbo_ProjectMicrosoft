using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Helpers
{
	public static class StoredProcedureCalls
	{
		//TODO: actually make these into stored procedure execs

		public static IEnumerable<Employee> USP_GetHistoricalEmployees(this DbSet<Employee> employees, DateTime systemTime)
		{
			return employees.FromSqlRaw("SELECT * FROM [Bumbo].[dbo].[Employees] FOR SYSTEM_TIME AS OF '{0}-{1}-{2}'", systemTime.Year, systemTime.Month, systemTime.Day);
		}

		public static IEnumerable<Employee> USP_GetHistoricalEmployees(this DbSet<Employee> employees, DateTime fromSystemTime, DateTime toSystemTime)
		{
			return employees.FromSqlRaw("SELECT * FROM [Bumbo].[dbo].[Employees] FOR SYSTEM_TIME BETWEEN '{0}-{1}-{2}' AND '{3}-{4}-{5}'", fromSystemTime.Year, fromSystemTime.Month, fromSystemTime.Day, toSystemTime.Year, toSystemTime.Month, toSystemTime.Day);
		}

		public static IEnumerable<ShiftWorked> USP_GetHistoricalShiftsWorked(this DbSet<ShiftWorked> shifts, DateTime systemTime)
		{
			return shifts.FromSqlRaw("SELECT * FROM [Bumbo].[dbo].[ShiftsWorked] FOR SYSTEM_TIME AS OF '{0}-{1}-{2}'", systemTime.Year, systemTime.Month, systemTime.Day);
		}

		public static IEnumerable<ShiftWorked> USP_GetHistoricalShiftsWorked(this DbSet<ShiftWorked> shifts, DateTime fromSystemTime, DateTime toSystemTime)
		{
			return shifts.FromSqlRaw("SELECT * FROM [Bumbo].[dbo].[ShiftsWorked] FOR SYSTEM_TIME BETWEEN '{0}-{1}-{2}' AND '{3}-{4}-{5}'", fromSystemTime.Year, fromSystemTime.Month, fromSystemTime.Day, toSystemTime.Year, toSystemTime.Month, toSystemTime.Day);
		}
	}
}
