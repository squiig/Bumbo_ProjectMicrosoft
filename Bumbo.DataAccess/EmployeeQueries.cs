using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
	public class EmployeeQueries
	{
		public Employee GetByUserIdWithBranch(string id, ApplicationDbContext context)
		{
			return context.Employees.Where(e => e.UserId == id).Include(e => e.Branch).FirstOrDefault();
		}
	}
}
