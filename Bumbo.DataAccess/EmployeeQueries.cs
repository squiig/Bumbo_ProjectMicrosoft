using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
	public static class EmployeeQueries
	{
		public static Employee GetByUserId(this DbSet<Employee> employees, string userId)
		{
			return employees.FirstOrDefault(e => e.UserId == userId);
		}
	}
}
