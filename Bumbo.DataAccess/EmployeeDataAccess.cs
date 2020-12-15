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
			Employee toremove = ctx.Employees.Where(e => e.UserId == userId).FirstOrDefault();

			if (toremove == null)
			{
				throw new ArgumentException();
			}

			ctx.Attach(toremove);
			ctx.Employees.Remove(toremove);
			ctx.SaveChanges();

			return ctx.Employees.Where(e => e.UserId == userId).FirstOrDefault() != null ? true : false;
		}
	}
}
