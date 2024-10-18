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
    public class EvaluationCriteriasController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public EvaluationCriteriasController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: EvaluationCriterias
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.EvaluationCriteria.Include(e => e.Criteria).Include(e => e.Evaluation).Include(e => e.SubCriteria);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: EvaluationCriterias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluationCriteria = await _context.EvaluationCriteria
                .Include(e => e.Criteria)
                .Include(e => e.Evaluation)
                .Include(e => e.SubCriteria)
                .FirstOrDefaultAsync(m => m.EvaluationCriteriaId == id);
            if (evaluationCriteria == null)
            {
                return NotFound();
            }

            return View(evaluationCriteria);
        }

        // GET: EvaluationCriterias/Create
        public IActionResult Create()
        {
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId");
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId");
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId");
            return View();
        }

        // POST: EvaluationCriterias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EvaluationCriteriaId,CriteriaId,SubCriteriaId,EvaluationId,TotalScore,Average,Comment")] EvaluationCriteria evaluationCriteria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evaluationCriteria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", evaluationCriteria.CriteriaId);
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId", evaluationCriteria.EvaluationId);
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId", evaluationCriteria.SubCriteriaId);
            return View(evaluationCriteria);
        }

        // GET: EvaluationCriterias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluationCriteria = await _context.EvaluationCriteria.FindAsync(id);
            if (evaluationCriteria == null)
            {
                return NotFound();
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", evaluationCriteria.CriteriaId);
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId", evaluationCriteria.EvaluationId);
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId", evaluationCriteria.SubCriteriaId);
            return View(evaluationCriteria);
        }

        // POST: EvaluationCriterias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EvaluationCriteriaId,CriteriaId,SubCriteriaId,EvaluationId,TotalScore,Average,Comment")] EvaluationCriteria evaluationCriteria)
        {
            if (id != evaluationCriteria.EvaluationCriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evaluationCriteria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EvaluationCriteriaExists(evaluationCriteria.EvaluationCriteriaId))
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
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", evaluationCriteria.CriteriaId);
            ViewData["EvaluationId"] = new SelectList(_context.Evaluation, "EvaluationId", "EvaluationId", evaluationCriteria.EvaluationId);
            ViewData["SubCriteriaId"] = new SelectList(_context.SubCriteria, "SubCriteriaId", "SubCriteriaId", evaluationCriteria.SubCriteriaId);
            return View(evaluationCriteria);
        }

        // GET: EvaluationCriterias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluationCriteria = await _context.EvaluationCriteria
                .Include(e => e.Criteria)
                .Include(e => e.Evaluation)
                .Include(e => e.SubCriteria)
                .FirstOrDefaultAsync(m => m.EvaluationCriteriaId == id);
            if (evaluationCriteria == null)
            {
                return NotFound();
            }

            return View(evaluationCriteria);
        }

        // POST: EvaluationCriterias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evaluationCriteria = await _context.EvaluationCriteria.FindAsync(id);
            if (evaluationCriteria != null)
            {
                _context.EvaluationCriteria.Remove(evaluationCriteria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EvaluationCriteriaExists(int id)
        {
            return _context.EvaluationCriteria.Any(e => e.EvaluationCriteriaId == id);
        }
    }
}
