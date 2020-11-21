using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using System.Collections.Generic;
using System.Linq;
namespace Bumbo.BusinessLogic
{
	// voorbeeld gebruik hiervan in HomeController.cs
	public class NormLogic
	{
		public Norm AddNorm(int? branchId, string task, string description, int amount, int minutes)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);

			Norm newNorm = ctx.Norms.Add(new Norm
			{
				Task = task,
				Description = description,
				Amount = amount,
				Minutes = minutes
			}).Entity;

			if (branchId.HasValue)
			{
				newNorm.Branches.Add(new BranchNorms
				{
					Branch = ctx.Branches.Find(branchId),
					Norm = newNorm,
					Amount = newNorm.Amount,
					Minutes = newNorm.Minutes
				});
			}

			ctx.SaveChanges();
			return newNorm;
		}

		public List<Norm> GetAllGeneralNorms()
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Norms.ToList();
		}

		public List<Norm> GetAllBranchSpecificNorms(int branchId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Norms.Where(n => n.Branches.Where(b => b.BranchId == branchId).Any()).ToList();
		}

		public Norm GetNorm(int id)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Norms.Find(id);
		}

		public Norm UpdateNorm(int id, int? branchId, string task, string description, int amount, int minutes)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);

			Norm norm = ctx.Norms.Find(id);
			norm.Task = task;
			norm.Description = description;
			norm.Amount = amount;
			norm.Minutes = minutes;

			if (branchId.HasValue)
			{
				norm.Branches.Add(new BranchNorms
				{
					Branch = ctx.Branches.Find(branchId),
					Norm = norm,
					Amount = norm.Amount,
					Minutes = norm.Minutes
				});
			}

			ctx.SaveChanges();

			return norm;
		}

		public Norm DeleteNorm(int id)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);

			Norm norm = ctx.Norms.Find(id);

			if (norm == null)
			{
				return null;
			}

			ctx.Norms.Remove(norm);
			ctx.SaveChanges();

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
