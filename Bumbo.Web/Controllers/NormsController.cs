using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Bumbo.Web.Controllers
{
	[Authorize(Roles = Constants.MANAGER_ROLE)]
	public class NormsController : Controller
	{
		private readonly NormLogic NormLogic;
		//TODO: Afschermen
		private const int TESTBRANCHID = 1;

		public NormsController()
		{
			NormLogic = new NormLogic();
		}

		// GET: Norms
		public IActionResult Index()
		{
			return View(NormLogic.GetAllBranchSpecificNorms(TESTBRANCHID));
		}

		// GET: Norms/Details/5
		public IActionResult Details(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			Norm norm = NormLogic.GetNorm(TESTBRANCHID, id.Value);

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
				NormLogic.AddNorm(TESTBRANCHID, norm);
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

			Norm norm = NormLogic.GetNorm(TESTBRANCHID, id.Value);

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
					NormLogic.UpdateNorm(TESTBRANCHID, norm);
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

			Norm norm = NormLogic.GetAllBranchSpecificNorms(TESTBRANCHID)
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
			Norm norm = NormLogic.DeleteNorm(TESTBRANCHID, id);
			return RedirectToAction(nameof(Index));
		}

		private bool NormExists(int id)
		{
			return NormLogic.GetAllBranchSpecificNorms(TESTBRANCHID).Any(e => e.Id == id);
		}
	}
}
