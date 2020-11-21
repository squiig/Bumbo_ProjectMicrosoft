using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Bumbo.Web.Controllers
{
	public class NormsController : Controller
	{
		private readonly NormLogic Repository;
		//Afschermeen moet nog gebeuren
		private const int TESTBRANCHID = 1;

		public NormsController()
		{
			Repository = new NormLogic();
		}

		// GET: Norms
		public IActionResult Index()
		{
			return View(Repository.GetAllBranchSpecificNorms(TESTBRANCHID));
		}

		// GET: Norms/Details/5
		public IActionResult Details(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			Norm norm = Repository.GetAllBranchSpecificNorms(TESTBRANCHID)
				.FirstOrDefault(m => m.Id == id);
			if (norm == null)
			{
				return NotFound();
			}

			return View(norm);
		}

		// GET: Norms/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: Norms/Create
		// To protect from overposting attacks, enable the specific properties you want to bind to, for 
		// more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Create([Bind("Id,Task,Description,Minutes,Amount")] Norm norm)
		{
			if (ModelState.IsValid)
			{
				Repository.AddNorm(TESTBRANCHID, norm);
				return RedirectToAction(nameof(Index));
			}
			return View(norm);
		}

		// GET: Norms/Edit/5
		public IActionResult Edit(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			Norm norm = Repository.GetNorm(id.Value);

			if (norm == null)
			{
				return NotFound();
			}
			return View(norm);
		}

		// POST: Norms/Edit/5
		// To protect from overposting attacks, enable the specific properties you want to bind to, for 
		// more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Edit(int id, [Bind("Id,Task,Description,Minutes,Amount")] Norm norm)
		{
			if (id != norm.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					Repository.UpdateNorm(TESTBRANCHID, norm);
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!NormExists(norm.Id))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(Index));
			}
			return View(norm);
		}

		// GET: Norms/Delete/5
		public IActionResult Delete(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			Norm norm = Repository.GetAllBranchSpecificNorms(TESTBRANCHID)
				.FirstOrDefault(m => m.Id == id);
			if (norm == null)
			{
				return NotFound();
			}

			return View(norm);
		}

		// POST: Norms/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public IActionResult DeleteConfirmed(int id)
		{
			Norm norm = Repository.DeleteNorm(id);
			Repository.GetAllBranchSpecificNorms(TESTBRANCHID).Remove(norm);
			return RedirectToAction(nameof(Index));
		}

		private bool NormExists(int id)
		{
			return Repository.GetAllBranchSpecificNorms(TESTBRANCHID).Any(e => e.Id == id);
		}
	}
}
