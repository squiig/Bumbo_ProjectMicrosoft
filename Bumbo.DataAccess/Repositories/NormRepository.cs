using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Repositories
{
	public class NormRepository : EFCoreRepository<Norm>, INormRepository
	{
		private ApplicationDbContext BumboContext { get; }

		public NormRepository(ApplicationDbContext ctx) : base(ctx)
		{
			BumboContext = ctx;
		}

		public Norm Get(int id)
		{
			return base.Get(id);
		}

		public Norm GetByBranchAndTask(int branchId, string task)
		{
			return BumboContext.Norms.FirstOrDefault(n => n.Branch.Id == branchId && n.Task.Equals(task));
		}

		public List<Norm> GetAllGeneral()
		{
			return BumboContext.Norms.Where(n => n.Branch == null).ToList();
		}

		public List<Norm> GetAllBranchSpecific(int branchId)
		{
			return BumboContext.Norms.Where(n => n.Branch.Id == branchId).ToList();
		}
	}
}
