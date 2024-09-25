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


        // GET: Criteria
        public async Task<IActionResult> Index()
        {
            var criteriaList = await _context.Criteria
                .Include(c => c.Sub_Criterias) // Include Sub_Criterias for descriptions
                .ToListAsync();

            var viewModel = criteriaList.Select(c => new CriteriaCreateViewModel
            {
                CriteriaId = c.CriteriaId,
                CriteriaName = c.CriteriaName,
                Descriptions = c.Sub_Criterias.Select(sc => sc.Description).ToList() // Get descriptions from Sub_Criterias
            }).ToList();

            return View(viewModel);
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
            var model = new CriteriaCreateViewModel
            {
                Descriptions = new List<string>() // Initialize descriptions
            };
            return View(model);
        }

        // POST: Criteria/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CriteriaCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Create the Criteria entity
                var criteria = new Criteria
                {
                    CriteriaName = viewModel.CriteriaName,
                    Sub_Criterias = new List<Sub_Criteria>() // Initialize the Sub_Criterias list
                };

                // Add descriptions as Sub_Criteria
                if (viewModel.Descriptions != null && viewModel.Descriptions.Count > 0)
                {
                    for (int i = 0; i < viewModel.Descriptions.Count; i++)
                    {
                        var description = viewModel.Descriptions[i];
                        if (!string.IsNullOrWhiteSpace(description))
                        {
                            var subCriteria = new Sub_Criteria
                            {
                                Criteria = criteria,
                                Description = description
                            };
                            criteria.Sub_Criterias.Add(subCriteria); // Add to the Criteria's Sub_Criterias list
                        }
                    }
                }

                _context.Add(criteria); // Add Criteria (which includes Sub_Criterias)
                await _context.SaveChangesAsync(); // Save changes to the database
                return RedirectToAction(nameof(Index)); // Redirect to Index after saving
            }

            return View(viewModel); // Return the view with validation errors if not valid
        }




        // GET: Criteria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var criteria = await _context.Criteria.FindAsync(id);
            if (criteria == null)
            {
                return NotFound();
            }
            return View(criteria);
        }

        // POST: Criteria/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("CriteriaId,CriteriaName")] Criteria criteria)
        {
            if (id != criteria.CriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(criteria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CriteriaExists(criteria.CriteriaId))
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
            return View(criteria);
        }

        // GET: Criteria/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

        // POST: Criteria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var criteria = await _context.Criteria.FindAsync(id);
            if (criteria != null)
            {
                _context.Criteria.Remove(criteria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CriteriaExists(int? id)
        {
            return _context.Criteria.Any(e => e.CriteriaId == id);
        }
    }
}
