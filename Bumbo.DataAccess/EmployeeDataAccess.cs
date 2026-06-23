using Bumbo.DataAccess.Models;
using System;
using System.Linq;

namespace Bumbo.DataAccess
{
	public class EmployeeDataAccess : DataAccess
	{
		public Employee GetEmployeeByUserId(string userId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Employees.GetByUserId(userId);
		}

		public bool DeleteEmployeeByUserId(string userId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			Employee toRemove = ctx.Employees.Where(e => e.UserId == userId).FirstOrDefault();

			if (toRemove == null)
			{
				throw new ArgumentException();
			}

			ctx.Employees.Remove(toRemove);
			ctx.SaveChanges();

			return ctx.Employees.Where(e => e.UserId == userId).FirstOrDefault() != null;
		}
	}
}
