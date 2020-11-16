using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;

namespace Bumbo.DataAccess.Repositories
{
	public class NormRepository : EFCoreRepository<Norm>, INormRepository
	{
		public NormRepository(ApplicationDbContext ctx) : base(ctx)
		{ }

		public Norm GetByBranchAndTask(int branchId, string task)
		{
			return DbSet.FirstOrDefault(n => n.Branch.Id == branchId && n.Task.Equals(task));
		}

		public List<Norm> GetAllGeneral()
		{
			return DbSet.Where(n => n.Branch == null).ToList();
		}

		public List<Norm> GetAllBranchSpecific(int branchId)
		{
			return DbSet.Where(n => n.Branch.Id == branchId).ToList();
		}
	}
}
