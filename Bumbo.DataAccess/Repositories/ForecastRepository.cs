using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Bumbo.DataAccess.Repositories
{
	public class ForecastRepository : EFCoreRepository<Forecast>, IForecastRepository
	{
		public ForecastRepository(ApplicationDbContext ctx) : base(ctx)
		{ }

		public Forecast Get(int branchId, DateTime dateTime, string departmentName)
		{
			object[] keys = new object[] { branchId, dateTime, departmentName };
			return base.Get(keys);
		}

		public List<Forecast> GetByBranch(int branchId)
		{
			return Context.Forecasts.Where(n => n.BranchId == branchId).ToList();
		}

		public List<Forecast> GetByBranchAndDate(int branchId, DateTime dateTime)
		{
			return Context.Forecasts.Where(n => n.BranchId == branchId && n.Date.Date == dateTime.Date).ToList();
		}

		public List<Forecast> GetByBranchAndDepartment(int branchId, string departmentName)
		{
			return Context.Forecasts.Where(n => n.BranchId == branchId && n.DepartmentName.Equals(departmentName)).ToList();
		}
	}
}
