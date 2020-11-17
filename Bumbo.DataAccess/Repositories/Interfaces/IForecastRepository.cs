using Bumbo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
	public interface IForecastRepository : IRepository<Forecast>
	{
		List<Forecast> GetByBranchAndDate(int branchId, DateTime dateTime);
		List<Forecast> GetByBranchAndDepartment(int branchId, string departmentName);
		List<Forecast> GetByBranch(int branchId);
		Forecast Get(int branchId, DateTime dateTime, string departmentName);
	}
}
