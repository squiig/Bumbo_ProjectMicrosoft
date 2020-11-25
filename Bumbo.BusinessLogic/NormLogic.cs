using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
	// voorbeeld gebruik hiervan in HomeController
	public class NormLogic
	{
		private ApplicationDbContext _context;

		public NormLogic()
		{
			_context = new ContextFactory().CreateDbContext(null);
		}

		public Norm AddNorm(int? branchId, string task, string description, int amount, int minutes)
		{
			Norm newNorm;

			Branch branch = null;

			if (branchId.HasValue)
			{
				// fetch branch from branch repo
			}

			newNorm = _context.Norms.Add(new Norm
			{
				Branch = branch,
				Task = task,
				Description = description,
				Amount = amount,
				Minutes = minutes
			}).Entity;

			_context.SaveChanges();

			return newNorm;
		}

		// public List<Norm> GetAllGeneralNorms()
		// {
		// 	List<Norm> norms;
		// 	// norms = _context.Norms.GetAllGeneral();
		// 	return null;
		// }
		//
		// public List<Norm> GetAllBranchSpecificNorms(int branchId)
		// {
		// 	List<Norm> norms;
		//
		// 	using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
		// 	{
		// 		norms = unit.Norms.GetAllBranchSpecific(branchId);
		// 	}
		//
		// 	return norms;
		// }
		//
		// public Norm GetNormByBranchAndTask(int branchId, string task)
		// {
		// 	Norm norm;
		//
		// 	using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
		// 	{
		// 		norm = unit.Norms.GetByBranchAndTask(branchId, task);
		// 	}
		//
		// 	return norm;
		// }
		//
		// public Norm GetNorm(int id)
		// {
		// 	Norm norm;
		//
		// 	using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
		// 	{
		// 		norm = unit.Norms.DbSet.Find(id);
		// 	}
		//
		// 	return norm;
		// }
		//
		// public Norm UpdateNorm(int id, int? branchId, string task, string description, int amount, int minutes)
		// {
		// 	Norm norm;
		//
		// 	using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
		// 	{
		// 		Branch branch = null;
		//
		// 		if (branchId.HasValue)
		// 		{
		// 			// fetch branch from branch repo
		// 		}
		//
		// 		norm = unit.Norms.DbSet.Find(id);
		// 		norm.Branch = branch;
		// 		norm.Task = task;
		// 		norm.Description = description;
		// 		norm.Amount = amount;
		// 		norm.Minutes = minutes;
		//
		// 		unit.Execute();
		// 	}
		//
		// 	return norm;
		// }
		//
		// public Norm DeleteNorm(int id)
		// {
		// 	Norm norm;
		//
		// 	using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
		// 	{
		// 		norm = unit.Norms.DbSet.Find(id);
		//
		// 		if (norm == null)
		// 			return null;
		//
		// 		unit.Norms.DbSet.Remove(norm);
		// 		unit.Execute();
		// 	}
		//
		// 	return norm;
		// }
	}
}
