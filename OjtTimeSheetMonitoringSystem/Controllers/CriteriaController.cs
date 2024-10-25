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
    public class CriteriaController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public CriteriaController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            // Fetch criteria with associated sub-criteria from the database
            var criteriaList = await _context.Criteria
                .Include(c => c.SubCriteria) // Include SubCriteria related to Criteria
                .ToListAsync();

            // Map criteria to view model
            var viewModelList = criteriaList.Select(c => new CriteriaSubCriteriaViewModel
            {
                CriteriaId = c.CriteriaId,
                CriteriaName = c.CriteriaName,
                SubCriterias = c.SubCriteria.Select(sc => new SubCriteriaDetailsViewModel
                {
                    SubCriteriaId = sc.SubCriteriaId,
                    Description = sc.Description,
                    Score = sc.Score // Assuming Score is an integer
                }).ToList()
            }).ToList();

            return View(viewModelList); // Return the populated view model to the view
        }





        // GET: Criteria/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var criteria = await _context.Criteria
                .FirstOrDefaultAsync(m => m.CriteriaId == id);
            if (criteria == null)
            {
                return NotFound();
            }

            return View(criteria);
        }

        // GET: Criteria/Create
        public IActionResult Create()
        {
            var viewModel = new CriteriaSubCriteriaViewModel();
            return View(viewModel);
        }


        // POST: Criteria/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CriteriaId,CriteriaName,SubCriterias")] CriteriaSubCriteriaViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var criteria = new Criteria
                {
                    CriteriaName = viewModel.CriteriaName,
                    SubCriteria = viewModel.SubCriterias.Select(sc => new SubCriteria
                    {
                        Description = sc.Description,
                        Score = 0 // Adjust as necessary, default score here is 0
                    }).ToList()
                };

                _context.Add(criteria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: Criteria/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var criteria = await _context.Criteria
                .Include(c => c.SubCriteria)
                .FirstOrDefaultAsync(c => c.CriteriaId == id);

            if (criteria == null)
            {
                return NotFound();
            }

            var viewModel = new CriteriaSubCriteriaViewModel
            {
                CriteriaId = criteria.CriteriaId,
                CriteriaName = criteria.CriteriaName,
                SubCriterias = criteria.SubCriteria.Select(sc => new SubCriteriaDetailsViewModel
                {
                    SubCriteriaId = sc.SubCriteriaId,
                    Description = sc.Description,
                    Score = null // or your desired default
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: Criteria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CriteriaSubCriteriaViewModel viewModel)
        {
            if (id != viewModel.CriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Criteria criteria = null;

                try
                {
                    criteria = await _context.Criteria
                        .Include(c => c.SubCriteria)
                        .FirstOrDefaultAsync(c => c.CriteriaId == id);

                    if (criteria == null)
                    {
                        return NotFound();
                    }

                    criteria.CriteriaName = viewModel.CriteriaName;
                    criteria.SubCriteria.Clear(); // Clear existing sub-criteria

                    foreach (var subCriteria in viewModel.SubCriterias)
                    {
                        criteria.SubCriteria.Add(new SubCriteria
                        {
                            SubCriteriaId = subCriteria.SubCriteriaId,
                            Description = subCriteria.Description,
                            Score = subCriteria.Score
                        });
                    }

                    _context.Update(criteria);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CriteriaExists(criteria?.CriteriaId ?? 0))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw; // Rethrow if there was an issue
                    }
                }
            }

            viewModel.SubCriterias = await _context.SubCriteria
                .Where(sc => sc.CriteriaId == id)
                .Select(sc => new SubCriteriaDetailsViewModel
                {
                    SubCriteriaId = sc.SubCriteriaId,
                    Description = sc.Description,
                    Score = sc.Score
                }).ToListAsync();

            return View(viewModel); // Return with validation errors
        }

        // Helper method to check if Criteria exists
        private bool CriteriaExists(int id)
        {
            return _context.Criteria.Any(e => e.CriteriaId == id);
        }


        // POST: Criteria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var criteria = await _context.Criteria.FindAsync(id);
            if (criteria != null)
            {
                _context.Criteria.Remove(criteria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

      
    }
}
