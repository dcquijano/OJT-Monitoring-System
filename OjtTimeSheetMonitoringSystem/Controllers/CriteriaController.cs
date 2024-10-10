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
                .Include(c => c.SubCriterias) // Include Sub_Criterias for descriptions
                .ToListAsync();

            var viewModel = criteriaList.Select(c => new CriteriaCreateViewModel
            {
                CriteriaId = c.CriteriaId,
                CriteriaName = c.CriteriaName,
                Descriptions = c.SubCriterias.Select(sc => sc.Description).ToList() // Get descriptions from Sub_Criterias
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
             .Include(c => c.SubCriterias)
             .FirstOrDefaultAsync(m => m.CriteriaId == id);
            if (criteria == null)
            {
                return NotFound();
            }

            return View(criteria);
        }

        [HttpGet]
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
                    SubCriterias = new List<SubCriteria>() // Initialize the Sub_Criterias list
                };

                // Add descriptions as Sub_Criteria
                if (viewModel.Descriptions != null && viewModel.Descriptions.Count > 0)
                {
                    for (int i = 0; i < viewModel.Descriptions.Count; i++)
                    {
                        var description = viewModel.Descriptions[i];
                        if (!string.IsNullOrWhiteSpace(description))
                        {
                            var subCriteria = new SubCriteria
                            {
                                Criteria = criteria,
                                Description = description
                            };
                            criteria.SubCriterias.Add(subCriteria); // Add to the Criteria's Sub_Criterias list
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

            var criteria = await _context.Criteria
                .Include(c => c.SubCriterias) // Include SubCriterias as descriptions
                .FirstOrDefaultAsync(m => m.CriteriaId == id);

            if (criteria == null)
            {
                return NotFound();
            }

            // Map the entity to the ViewModel
            var viewModel = new CriteriaCreateViewModel
            {
                CriteriaId = criteria.CriteriaId,
                CriteriaName = criteria.CriteriaName,
                Descriptions = criteria.SubCriterias.Select(sc => sc.Description).ToList() // Map SubCriteria descriptions
            };

            return View(viewModel);
        }



        // POST: Criteria/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CriteriaId,CriteriaName,Descriptions")] CriteriaCreateViewModel viewModel)
        {
            if (id != viewModel.CriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Fetch the criteria entity from the database
                    var criteria = await _context.Criteria
                        .Include(c => c.SubCriterias) // Ensure to include related SubCriterias (Descriptions)
                        .FirstOrDefaultAsync(m => m.CriteriaId == id);

                    if (criteria == null)
                    {
                        return NotFound();
                    }

                    // Update the CriteriaName
                    criteria.CriteriaName = viewModel.CriteriaName;

                    // Handle the updating of SubCriterias (assuming they act as descriptions)
                    // Clear existing SubCriterias
                    _context.SubCriterias.RemoveRange(criteria.SubCriterias);

                    // Add the new descriptions from the ViewModel as SubCriterias
                    if (viewModel.Descriptions != null)
                    {
                        foreach (var desc in viewModel.Descriptions)
                        {
                            criteria.SubCriterias.Add(new SubCriteria { Description = desc, CriteriaId = criteria.CriteriaId });
                        }
                    }

                    _context.Update(criteria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CriteriaExists(viewModel.CriteriaId ?? 0))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                // Redirect back to the Index or the appropriate action
                return RedirectToAction(nameof(Index));
            }

            // If we got here, something failed; return the same ViewModel to the view
            return View(viewModel);
        }


        // GET: Criteria/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var criteria = await _context.Criteria
                .Include(c => c.SubCriterias) // Include related SubCriterias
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
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var criteria = await _context.Criteria
                    .Include(c => c.SubCriterias)
                    .FirstOrDefaultAsync(c => c.CriteriaId == id);

                if (criteria != null)
                {
                    // Remove related SubCriterias first
                    if (criteria.SubCriterias != null && criteria.SubCriterias.Any())
                    {
                        _context.SubCriterias.RemoveRange(criteria.SubCriterias);
                    }

                    // Remove the Criteria itself
                    _context.Criteria.Remove(criteria);

                    // Save changes to the database
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error (uncomment ex variable name and add a logger)
                // Log.Error(ex, "Error deleting criteria");

                // Show a user-friendly error message
                TempData["Error"] = "An error occurred while trying to delete the criteria.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }


        private bool CriteriaExists(int id)
        {
            return _context.Criteria.Any(e => e.CriteriaId == id);
        }
    }
}
