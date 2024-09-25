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
    public class Sub_CriteriaController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public Sub_CriteriaController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: Sub_Criteria
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Sub_Criteria.Include(s => s.Criteria);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: Sub_Criteria/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sub_Criteria = await _context.Sub_Criteria
                .Include(s => s.Criteria)
                .FirstOrDefaultAsync(m => m.Sub_CriteriaId == id);
            if (sub_Criteria == null)
            {
                return NotFound();
            }

            return View(sub_Criteria);
        }

        // GET: Sub_Criteria/Create
        public IActionResult Create()
        {
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId");
            return View();
        }

        // POST: Sub_Criteria/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Sub_CriteriaId,CriteriaId,Description")] Sub_Criteria sub_Criteria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sub_Criteria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", sub_Criteria.CriteriaId);
            return View(sub_Criteria);
        }

        // GET: Sub_Criteria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sub_Criteria = await _context.Sub_Criteria.FindAsync(id);
            if (sub_Criteria == null)
            {
                return NotFound();
            }
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", sub_Criteria.CriteriaId);
            return View(sub_Criteria);
        }

        // POST: Sub_Criteria/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Sub_CriteriaId,CriteriaId,Description")] Sub_Criteria sub_Criteria)
        {
            if (id != sub_Criteria.Sub_CriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sub_Criteria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Sub_CriteriaExists(sub_Criteria.Sub_CriteriaId))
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
            ViewData["CriteriaId"] = new SelectList(_context.Criteria, "CriteriaId", "CriteriaId", sub_Criteria.CriteriaId);
            return View(sub_Criteria);
        }

        // GET: Sub_Criteria/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sub_Criteria = await _context.Sub_Criteria
                .Include(s => s.Criteria)
                .FirstOrDefaultAsync(m => m.Sub_CriteriaId == id);
            if (sub_Criteria == null)
            {
                return NotFound();
            }

            return View(sub_Criteria);
        }

        // POST: Sub_Criteria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sub_Criteria = await _context.Sub_Criteria.FindAsync(id);
            if (sub_Criteria != null)
            {
                _context.Sub_Criteria.Remove(sub_Criteria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Sub_CriteriaExists(int id)
        {
            return _context.Sub_Criteria.Any(e => e.Sub_CriteriaId == id);
        }
    }
}
