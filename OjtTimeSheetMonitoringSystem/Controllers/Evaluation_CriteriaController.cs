using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class Evaluation_CriteriaController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public Evaluation_CriteriaController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: Evaluation_Criteria
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Evaluation_Criteria.Include(e => e.Evaluation);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: Evaluation_Criteria/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation_Criteria = await _context.Evaluation_Criteria
                .Include(e => e.Evaluation)
                .FirstOrDefaultAsync(m => m.Evaluation_CriteriaId == id);
            if (evaluation_Criteria == null)
            {
                return NotFound();
            }

            return View(evaluation_Criteria);
        }

        // GET: Evaluation_Criteria/Create
        public IActionResult Create()
        {
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId");
            return View();
        }

        // POST: Evaluation_Criteria/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Evaluation_CriteriaId,EvaluationId,Average,Comments")] Evaluation_Criteria evaluation_Criteria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evaluation_Criteria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId", evaluation_Criteria.EvaluationId);
            return View(evaluation_Criteria);
        }

        // GET: Evaluation_Criteria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation_Criteria = await _context.Evaluation_Criteria.FindAsync(id);
            if (evaluation_Criteria == null)
            {
                return NotFound();
            }
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId", evaluation_Criteria.EvaluationId);
            return View(evaluation_Criteria);
        }

        // POST: Evaluation_Criteria/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Evaluation_CriteriaId,EvaluationId,Average,Comments")] Evaluation_Criteria evaluation_Criteria)
        {
            if (id != evaluation_Criteria.Evaluation_CriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evaluation_Criteria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Evaluation_CriteriaExists(evaluation_Criteria.Evaluation_CriteriaId))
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
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId", evaluation_Criteria.EvaluationId);
            return View(evaluation_Criteria);
        }

        // GET: Evaluation_Criteria/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation_Criteria = await _context.Evaluation_Criteria
                .Include(e => e.Evaluation)
                .FirstOrDefaultAsync(m => m.Evaluation_CriteriaId == id);
            if (evaluation_Criteria == null)
            {
                return NotFound();
            }

            return View(evaluation_Criteria);
        }

        // POST: Evaluation_Criteria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evaluation_Criteria = await _context.Evaluation_Criteria.FindAsync(id);
            if (evaluation_Criteria != null)
            {
                _context.Evaluation_Criteria.Remove(evaluation_Criteria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Evaluation_CriteriaExists(int id)
        {
            return _context.Evaluation_Criteria.Any(e => e.Evaluation_CriteriaId == id);
        }
    }
}
