using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
	public interface INormRepository : IRepository<Norm>
	{
		List<Norm> GetAllGeneral();

		List<Norm> GetAllBranchSpecific(int branchId);

		Norm GetByBranchAndTask(int branchId, string task);

		Norm Get(int id);
	}
}
