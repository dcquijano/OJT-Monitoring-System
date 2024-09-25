using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;


namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class EvaluationsController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public EvaluationsController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: Evaluations
        public async Task<IActionResult> Index()
        {
            var evaluations = await _context.Evaluation
              .Include(e => e.Ojt)
              .Include(e => e.Criteria)
              .ToListAsync();

            return View(evaluations);
        }

        // GET: Evaluations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation = await _context.Evaluation
                .Include(e => e.Criteria)
                .Include(e => e.Ojt)
                .FirstOrDefaultAsync(m => m.EvaluationId == id);
            if (evaluation == null)
            {
                return NotFound();
            }

            return View(evaluation);
        }

        // GET: Evaluation/Create
        public IActionResult Create()
        {
            // Get all criteria from the database
            var criteriaList = _context.Criteria.ToList();

            // Pass the criteria list to the view
            ViewData["CriteriaList"] = criteriaList;

            // Pass a list of OJTs for the dropdown
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");

            return View();
        }


        // POST: Evaluations/Create // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvaluationViewModel model)
        {
            if (model.CriteriaIds == null || model.Scores == null)
            {
                ModelState.AddModelError("", "CriteriaIds and Scores are required.");
                ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", model.OjtId);
                return View(model);
            }
            if (model.CriteriaIds.Count != model.Scores.Count)
            {
                ModelState.AddModelError("", "CriteriaIds and Scores must have the same count.");
                ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", model.OjtId);
                return View(model);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Iterate through all CriteriaIds to ensure validation
                    for (var i = 0; i < model.CriteriaIds.Count; i++)
                    {
                        if (!CriteriaExists(model.CriteriaIds[i]))
                        {
                            ModelState.AddModelError("", $"Criteria with ID {model.CriteriaIds[i]} does not exist.");
                            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", model.OjtId);
                            return View(model);
                        }
                        
                       

                        var evaluation = new Evaluation
                        {
                            EvaluationDate = DateTime.Now,
                            OjtId = model.OjtId,
                            CriteriaId = model.CriteriaIds[i],
                            Score = model.Scores[i],
                        };

                        _context.Add(evaluation);
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "Failed to save changes to database.");
                    ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", model.OjtId);
                    return View(model);
                }
            }

            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", model.OjtId);
            return View(model);
        }
            private bool CriteriaExists(int id)
        {
            return _context.Criteria.Any(e => e.CriteriaId == id);
        }


        // GET: Evaluations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation = await _context.Evaluation.FindAsync(id);
            if (evaluation == null)
            {
                return NotFound();
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaName", evaluation.CriteriaId);
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", evaluation.OjtId);
            return View(evaluation);
        }

        // POST: Evaluations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EvaluationId,EvaluationDate,OjtId,CriteriaId,Score")] Evaluation evaluation)
        {
            if (id != evaluation.EvaluationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evaluation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EvaluationExists(evaluation.EvaluationId))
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
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaName", evaluation.CriteriaId);
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", evaluation.OjtId);
            return View(evaluation);
        }

        // GET: Evaluations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation = await _context.Evaluation
                .Include(e => e.Criteria)
                .Include(e => e.Ojt)
                .FirstOrDefaultAsync(m => m.EvaluationId == id);
            if (evaluation == null)
            {
                return NotFound();
            }

            return View(evaluation);
        }

        // POST: Evaluations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evaluation = await _context.Evaluation.FindAsync(id);
            if (evaluation != null)
            {
                _context.Evaluation.Remove(evaluation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EvaluationExists(int id)
        {
            return _context.Evaluation.Any(e => e.EvaluationId == id);
        }
    }
}
