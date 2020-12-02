using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
	public static class EmployeeQueries
	{
		public static Employee GetByUserIdWithBranch(this DbSet<Employee> employees, string userId)
		{
			return employees.Where(e => e.UserId == userId).Include(e => e.Branch).FirstOrDefault();
		}
	}
}
