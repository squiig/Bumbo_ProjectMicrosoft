using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using System.Collections.Generic;
using System.Linq;
namespace Bumbo.BusinessLogic
{
	// voorbeeld gebruik hiervan in HomeController
	public class NormLogic
	{
		public Norm AddNorm(int? branchId, string task, string description, int amount, int minutes)
		{
			Norm newNorm = null;

			//Branch branch = null;

			//using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			//{
			//	if (branchId.HasValue)
			//	{
			//		// fetch branch from branch repo
			//	}

			//	newNorm = ctx.Norms.Add(new Norm
			//	{
			//		Branch = branch,
			//		Task = task,
			//		Description = description,
			//		Amount = amount,
			//		Minutes = minutes
			//	}).Entity;

			//	ctx.SaveChanges();
			//}

			return newNorm;
		}

		public List<Norm> GetAllGeneralNorms()
		{
			List<Norm> norms;
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				norms = ctx.Norms.ToList();
			}

			return norms;
		}

		public List<Norm> GetAllBranchSpecificNorms(int branchId)
		{
			List<Norm> norms= null;

			/*using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				norms = ctx.Norms.Where(n => n.BranchId == branchId).ToList();
			}*/

			return norms;
		}

		public Norm GetNorm(int id)
		{
			Norm norm;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				norm = ctx.Norms.Find(id);
			}

			return norm;
		}

		public Norm UpdateNorm(int id, int? branchId, string task, string description, int amount, int minutes)
		{
			Norm norm = null;

			//using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			//{
			//	Branch branch = null;

			//	if (branchId.HasValue)
			//	{
			//		fetch branch from branch repo
			//	}

			//	norm = ctx.Norms.Find(id);
			//	norm.Branches = branch;
			//	norm.Task = task;
			//	norm.Description = description;
			//	norm.Amount = amount;
			//	norm.Minutes = minutes;

			//	ctx.SaveChanges();
			//}

			return norm;
		}

		public Norm DeleteNorm(int id)
		{
			Norm norm;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				norm = ctx.Norms.Find(id);

				if (norm == null)
					return null;

				ctx.Norms.Remove(norm);
				ctx.SaveChanges();
			}

			return norm;
		}

		/*public Norm GetNormByBranchAndTask(int branchId, string task)
		{
			Norm norm;

			using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
			{
				norm = unit.Norms.GetByBranchAndTask(branchId, task);
			}

			return norm;
		}*/
	}
}
