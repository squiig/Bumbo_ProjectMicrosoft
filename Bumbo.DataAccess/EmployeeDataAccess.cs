using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.DataAccess
{
	public class EmployeeDataAccess : DataAccess
	{
		public Employee GetEmployeeByUserId(string userId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Employees.GetByUserId(userId);
		}

		public bool DeleteEmployeeByEmployeeId(string employeeId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			Employee toremove = ctx.Employees.Find(employeeId);
			ctx.Attach(toremove);
			ctx.Employees.Remove(toremove);
			ctx.SaveChanges();

			return ctx.Employees.Find(employeeId) != null ? true : false;
		}
	}
}
