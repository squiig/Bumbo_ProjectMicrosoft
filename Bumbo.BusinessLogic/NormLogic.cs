using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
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
				ctx.BranchNorms.Attach(new BranchNorms { Branch = branch, Norm = norm, Amount = norm.Amount, Minutes = norm.Minutes, Description = norm.Description });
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
			List<BranchNorms> branchNorms = ctx.BranchNorms
				.Where(b => b.BranchId == branchId)
				.Include(branchNorms => branchNorms.Norm)
				.ToList();

			List<Norm> result = new List<Norm>();

			foreach (BranchNorms branchNorm in branchNorms)
			{
				Norm norm = branchNorm.Norm;
				norm.Amount = branchNorm.Amount;
				norm.Minutes = branchNorm.Minutes;
				norm.Description = branchNorm.Description;
				result.Add(norm);
			}

			return result;
		}

		public List<Norm> GetAllBranchNorms(int branchId)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			List<Norm> norms = ctx.Norms
				.ToList();

			List<Norm> result = new List<Norm>();

			foreach (Norm norm in norms)
			{
				BranchNorms branchNorm = ctx.BranchNorms.Where(bn => bn.NormId == norm.Id && bn.BranchId == branchId).FirstOrDefault();
				if (branchNorm != null)
				{
					norm.Minutes = branchNorm.Minutes;
					norm.Amount = branchNorm.Amount;
					norm.Description = branchNorm.Description;
				}

				result.Add(norm);
			}

			return result;
		}

		public Norm GetNorm(int brancheId, int id)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);
			BranchNorms branchNorm = ctx.BranchNorms
				.Include(branchNorm => branchNorm.Norm)
				.Where(branchNorm => branchNorm.BranchId == brancheId)
				.FirstOrDefault(branchNorm => branchNorm.NormId == id);

			if (branchNorm == null)
			{
				return null;
			}

			branchNorm.Norm.Amount = branchNorm.Amount;
			branchNorm.Norm.Minutes = branchNorm.Minutes;
			branchNorm.Norm.Description = branchNorm.Description;

			return branchNorm.Norm;
		}

		public Norm GetNormByBranchAndTask(int branchId, string task)
		{
			Norm norm;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				Norm generalNorm = ctx.Norms.Where(n => n.Task.Equals(task)).FirstOrDefault();
				norm = GetNorm(branchId, generalNorm.Id) ?? generalNorm;
			}

			return norm;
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
					branchnorm.Description = norm.Description;
					ctx.BranchNorms.Update(branchnorm);
					ctx.SaveChanges();
				}
			};
			return norm;
		}

		public Norm DeleteNorm(int brancheId, int id)
		{
			using ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null);

			BranchNorms branchNorm = ctx.BranchNorms
				.Include(branchNorm => branchNorm.Norm)
				.Where(branchNorm => branchNorm.BranchId == brancheId)
				.FirstOrDefault(branchNorm => branchNorm.NormId == id);


			if (branchNorm == null)
			{
				return null;
			}

			ctx.BranchNorms.Remove(branchNorm);

			if (!(ctx.BranchNorms
				.Count(branchNorm => branchNorm.NormId == id) > 0))
			{
				ctx.Norms.Remove(ctx.Norms.Find(id));
			}
			ctx.SaveChanges();

			return branchNorm.Norm;
		}

		//Suggestie
		//een methode om BrancheNorms aan te vullen wanneer er een nieuwe branch wordt toegevoegd
		//public List<Norm> CopyDefaultNormSetForNewBranch(Branch branch);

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
