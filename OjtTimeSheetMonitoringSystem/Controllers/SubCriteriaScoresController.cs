using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class SubCriteriaScoresController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public SubCriteriaScoresController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: SubCriteriaScores
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.SubCriteriaScore.Include(s => s.EvaluationCriteria).Include(s => s.SubCriteria);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: SubCriteriaScores/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCriteriaScore = await _context.SubCriteriaScore
                .Include(s => s.EvaluationCriteria)
                .Include(s => s.SubCriteria)
                .FirstOrDefaultAsync(m => m.SubCriteriaScoreId == id);
            if (subCriteriaScore == null)
            {
                return NotFound();
            }

            return View(subCriteriaScore);
        }

        // GET: SubCriteriaScores/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["EvaluationCriteriaId"] = new SelectList(_context.EvaluationCriteria, "EvaluationCriteriaId", "EvaluationCriteriaId");
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId");
            return View();
        }

        // POST: SubCriteriaScores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubCriteriaScoreId,EvaluationCriteriaId,SubCriteriaId,Score")] SubCriteriaScore subCriteriaScore)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subCriteriaScore);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EvaluationCriteriaId"] = new SelectList(_context.EvaluationCriteria, "EvaluationCriteriaId", "EvaluationCriteriaId", subCriteriaScore.EvaluationCriteriaId);
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId", subCriteriaScore.SubCriteriaId);
            return View(subCriteriaScore);
        }

        // GET: SubCriteriaScores/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCriteriaScore = await _context.SubCriteriaScore.FindAsync(id);
            if (subCriteriaScore == null)
            {
                return NotFound();
            }
            ViewData["EvaluationCriteriaId"] = new SelectList(_context.EvaluationCriteria, "EvaluationCriteriaId", "EvaluationCriteriaId", subCriteriaScore.EvaluationCriteriaId);
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId", subCriteriaScore.SubCriteriaId);
            return View(subCriteriaScore);
        }

        // POST: SubCriteriaScores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SubCriteriaScoreId,EvaluationCriteriaId,SubCriteriaId,Score")] SubCriteriaScore subCriteriaScore)
        {
            if (id != subCriteriaScore.SubCriteriaScoreId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subCriteriaScore);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubCriteriaScoreExists(subCriteriaScore.SubCriteriaScoreId))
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
            ViewData["EvaluationCriteriaId"] = new SelectList(_context.EvaluationCriteria, "EvaluationCriteriaId", "EvaluationCriteriaId", subCriteriaScore.EvaluationCriteriaId);
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId", subCriteriaScore.SubCriteriaId);
            return View(subCriteriaScore);
        }

        // GET: SubCriteriaScores/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCriteriaScore = await _context.SubCriteriaScore
                .Include(s => s.EvaluationCriteria)
                .Include(s => s.SubCriteria)
                .FirstOrDefaultAsync(m => m.SubCriteriaScoreId == id);
            if (subCriteriaScore == null)
            {
                return NotFound();
            }

            return View(subCriteriaScore);
        }

        // POST: SubCriteriaScores/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subCriteriaScore = await _context.SubCriteriaScore.FindAsync(id);
            if (subCriteriaScore != null)
            {
                _context.SubCriteriaScore.Remove(subCriteriaScore);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        private bool SubCriteriaScoreExists(int id)
        {
            return _context.SubCriteriaScore.Any(e => e.SubCriteriaScoreId == id);
        }
    }
}
