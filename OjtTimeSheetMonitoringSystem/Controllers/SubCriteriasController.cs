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
    public class SubCriteriasController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public SubCriteriasController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: SubCriterias
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.SubCriteria.Include(s => s.Criteria);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: SubCriterias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCriteria = await _context.SubCriteria
                .Include(s => s.Criteria)
                .FirstOrDefaultAsync(m => m.SubCriteriaId == id);
            if (subCriteria == null)
            {
                return NotFound();
            }

            return View(subCriteria);
        }

        // GET: SubCriterias/Create
        public IActionResult Create()
        {
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId");
            return View();
        }

        // POST: SubCriterias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubCriteriaId,CriteriaId,Description,Score")] SubCriteria subCriteria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subCriteria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", subCriteria.CriteriaId);
            return View(subCriteria);
        }

        // GET: SubCriterias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCriteria = await _context.SubCriteria.FindAsync(id);
            if (subCriteria == null)
            {
                return NotFound();
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", subCriteria.CriteriaId);
            return View(subCriteria);
        }

        // POST: SubCriterias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SubCriteriaId,CriteriaId,Description,Score")] SubCriteria subCriteria)
        {
            if (id != subCriteria.SubCriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subCriteria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubCriteriaExists(subCriteria.SubCriteriaId))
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
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", subCriteria.CriteriaId);
            return View(subCriteria);
        }

        // GET: SubCriterias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCriteria = await _context.SubCriteria
                .Include(s => s.Criteria)
                .FirstOrDefaultAsync(m => m.SubCriteriaId == id);
            if (subCriteria == null)
            {
                return NotFound();
            }

            return View(subCriteria);
        }

        // POST: SubCriterias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subCriteria = await _context.SubCriteria.FindAsync(id);
            if (subCriteria != null)
            {
                _context.SubCriteria.Remove(subCriteria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubCriteriaExists(int id)
        {
            return _context.SubCriteria.Any(e => e.SubCriteriaId == id);
        }
    }
}
