//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using OjtTimeSheetMonitoringSystem.Data;
//using OjtTimeSheetMonitoringSystem.Models;

//namespace OjtTimeSheetMonitoringSystem.Controllers
//{
//    public class ProgressMonitoringsController : Controller
//    {
//        private readonly OjtTimeSheetMonitoringSystemContext _context;

//        public ProgressMonitoringsController(OjtTimeSheetMonitoringSystemContext context)
//        {
//            _context = context;
//        }

//        // GET: ProgressMonitorings
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Index()
//        {
//            var ojtTimeSheetMonitoringSystemContext = _context.ProgressMonitoring.Include(p => p.Tasks);
//            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
//        }

//        // GET: ProgressMonitorings/Details/5
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var progressMonitoring = await _context.ProgressMonitoring
//                .Include(p => p.Tasks)
//                .FirstOrDefaultAsync(m => m.ProgressMonitoringId == id);
//            if (progressMonitoring == null)
//            {
//                return NotFound();
//            }

//            return View(progressMonitoring);
//        }

//        // GET: ProgressMonitorings/Create
//        [Authorize(Roles = "Admin")]
//        public IActionResult Create()
//        {
//            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "TaskName");
//            return View();
//        }

//        // POST: ProgressMonitorings/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [Authorize(Roles = "Admin")]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("ProgressMonitoringId,TaskId,Comments,CreatedDate")] ProgressMonitoring progressMonitoring)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(progressMonitoring);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "TaskName", progressMonitoring.TaskId);
//            return View(progressMonitoring);
//        }

//        // GET: ProgressMonitorings/Edit/5
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var progressMonitoring = await _context.ProgressMonitoring.FindAsync(id);
//            if (progressMonitoring == null)
//            {
//                return NotFound();
//            }
//            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "TaskName", progressMonitoring.TaskId);
//            return View(progressMonitoring);
//        }

//        // POST: ProgressMonitorings/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [Authorize(Roles = "Admin")]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("ProgressMonitoringId,TaskName,Comments,CreatedDate")] ProgressMonitoring progressMonitoring)
//        {
//            if (id != progressMonitoring.ProgressMonitoringId)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(progressMonitoring);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!ProgressMonitoringExists(progressMonitoring.ProgressMonitoringId))
//                    {
//                        return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "TaskName", progressMonitoring.TaskId);
//            return View(progressMonitoring);
//        }

//        [Authorize(Roles = "Admin")]
//        // GET: ProgressMonitorings/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var progressMonitoring = await _context.ProgressMonitoring
//                .Include(p => p.Tasks)
//                .FirstOrDefaultAsync(m => m.ProgressMonitoringId == id);
//            if (progressMonitoring == null)
//            {
//                return NotFound();
//            }

//            return View(progressMonitoring);
//        }

//        // POST: ProgressMonitorings/Delete/5
//        [Authorize(Roles = "Admin")]
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var progressMonitoring = await _context.ProgressMonitoring.FindAsync(id);
//            if (progressMonitoring != null)
//            {
//                _context.ProgressMonitoring.Remove(progressMonitoring);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        [Authorize(Roles = "Admin")]
//        private bool ProgressMonitoringExists(int id)
//        {
//            return _context.ProgressMonitoring.Any(e => e.ProgressMonitoringId == id);
//        }
//    }
//}
