using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.Controllers
{
    public class NormsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NormsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Norms
        public async Task<IActionResult> Index()
        {
            return View(await _context.Norms.ToListAsync());
        }

        // GET: Norms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var norm = await _context.Norms
                .FirstOrDefaultAsync(m => m.Id == id);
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
        public async Task<IActionResult> Create([Bind("Id,Task,Description,Minutes,Amount")] Norm norm)
        {
            if (ModelState.IsValid)
            {
                _context.Add(norm);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(norm);
        }

        // GET: Norms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var norm = await _context.Norms.FindAsync(id);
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,Task,Description,Minutes,Amount")] Norm norm)
        {
            if (id != norm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(norm);
                    await _context.SaveChangesAsync();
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
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var norm = await _context.Norms
                .FirstOrDefaultAsync(m => m.Id == id);
            if (norm == null)
            {
                return NotFound();
            }

            return View(norm);
        }

        // POST: Norms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var norm = await _context.Norms.FindAsync(id);
            _context.Norms.Remove(norm);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NormExists(int id)
        {
            return _context.Norms.Any(e => e.Id == id);
        }
    }
}
