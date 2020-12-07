using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess
{
	public class EmployeeDataAccess : DataAccess
	{
		public Employee GetEmployeeByUserId(string userId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Employees.GetByUserId(userId);
		}
	}
}
