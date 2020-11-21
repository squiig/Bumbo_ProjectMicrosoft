using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using System.Collections.Generic;
using System.Linq;
namespace Bumbo.BusinessLogic
{
	// voorbeeld gebruik hiervan in HomeController.cs
	public class NormLogic
	{
		public Norm AddNorm(int? branchId, Norm norm)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			Norm newNorm = norm;
			ctx.Norms.Add(norm);

			if (branchId.HasValue)
			{
				Branch branch = ctx.Branches.Find(branchId);
				ctx.BranchNorms.Attach(new BranchNorms { Branch = branch, Norm = norm, Amount = norm.Amount.Value, Minutes = norm.Amount.Value });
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
			return ctx.Norms.Where(n => n.BranchNorms.Where(b => b.BranchId == branchId).Any()).ToList();
		}

		public Norm GetNorm(int id)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			return ctx.Norms.Find(id);
		}

		public Norm UpdateNorm(int? brancheId, Norm norm)
		{
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				if (brancheId.HasValue)
				{
					BranchNorms branchnorm = ctx.BranchNorms.Find(brancheId, norm.Id);
					ctx.Entry(branchnorm);
					branchnorm.Amount = norm.Amount;
					branchnorm.Minutes = norm.Minutes;
					ctx.BranchNorms.Update(branchnorm);
					ctx.SaveChanges();
				}
			};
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

		//Moved from Norm.cs to NormLogic.cs
		//public float? StockingShelvesHoursOfWork(int amount) => Minutes.HasValue ? amount * Minutes / 60 : null;
		//public float? HoursOfWorkOnDepartment(int customers) => Amount.HasValue ? customers / Amount : null;
		//public float? Mirroring(float meters) => Amount.HasValue && Minutes.HasValue ? meters / Amount * Minutes : null;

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
