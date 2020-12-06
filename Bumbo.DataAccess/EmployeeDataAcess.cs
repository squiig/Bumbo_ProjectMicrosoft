namespace Bumbo.DataAccess
{
	public class EmployeeDataAcess : DataAccess
	{
		public static string GetEmployeeByUserId(string userId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Employees.GetByUserId(userId).Id;
		}
	}
}
