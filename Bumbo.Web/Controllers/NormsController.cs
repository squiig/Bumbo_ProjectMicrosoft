using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;
using Roles = Bumbo.BusinessLogic.Helpers.Roles;

namespace Bumbo.Web.Controllers
{
	[Authorize(Roles = Roles.MANAGER)]
	public class NormsController : Controller
	{
		private readonly NormLogic _normLogic;
		//TODO: Afschermen
		private const int TEST_BRANCH_ID = 1;

		public NormsController()
		{
			_normLogic = new NormLogic();
		}

		// GET: Norms
		public IActionResult Index()
		{
			return View(_normLogic.GetAllBranchSpecificNorms(TEST_BRANCH_ID));
		}

		// GET: Norms/Details/5
		public IActionResult Details(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			Norm norm = _normLogic.GetNorm(TEST_BRANCH_ID, id.Value);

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
				_normLogic.AddNorm(TEST_BRANCH_ID, norm);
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

			Norm norm = _normLogic.GetNorm(TEST_BRANCH_ID, id.Value);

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
					_normLogic.UpdateNorm(TEST_BRANCH_ID, norm);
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

			Norm norm = _normLogic.GetAllBranchSpecificNorms(TEST_BRANCH_ID)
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
			Norm norm = _normLogic.DeleteNorm(TEST_BRANCH_ID, id);
			return RedirectToAction(nameof(Index));
		}

		private bool NormExists(int id)
		{
			return _normLogic.GetAllBranchSpecificNorms(TEST_BRANCH_ID).Any(e => e.Id == id);
		}
	}
}
