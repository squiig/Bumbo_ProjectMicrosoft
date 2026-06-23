using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Bumbo.BusinessLogic
{
	public class DepartmentLogic
	{
		public List<string> GetDepartmentNames()
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				return context.Departments.Select(x => x.Name).ToList();
			}
		}
	}
}
