using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class Evaluation_CriteriaController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public Evaluation_CriteriaController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Fetch evaluations including related OJT, SubCriteria, and Criteria
            var evaluations = _context.Evaluations
                .Include(e => e.Ojt) // Include Ojt entity
                .Include(e => e.SubCriteria) // Include SubCriteria entity
                    .ThenInclude(sc => sc.Criteria) // Include Criteria within SubCriteria
                .Include(e => e.EvaluationCriterias) // Include EvaluationCriteria
                .Select(e => new EvaluationCriteriaViewModel
                {
                    EvaluationId = e.EvaluationId,
                    OjtId = e.OjtId,
                    FullName = e.Ojt != null ? e.Ojt.FullName : "N/A", // Handle null Ojt case
                    CriteriaId = e.SubCriteria != null ? e.SubCriteria.CriteriaId : null, // Get Criteria ID
                    CriteriaName = e.SubCriteria != null && e.SubCriteria.Criteria != null
                                   ? e.SubCriteria.Criteria.CriteriaName
                                   : "N/A", // Get Criteria Name if available
                    SubCriteriaId = e.SubCriteriaId,
                    Description = e.SubCriteria != null ? e.SubCriteria.Description : "N/A", // Get SubCriteria Description
                    Score = e.Score,
                    // Calculate the average by taking the average of the related EvaluationCriterias
                    Average = e.EvaluationCriterias.Any()
                              ? e.EvaluationCriterias.Average(ec => ec.Average)
                              : null, // Calculate the average of scores
                                      // Join all comments related to this evaluation, separated by commas (if more than one exists)
                    Comment = e.EvaluationCriterias.Any()
                              ? string.Join(", ", e.EvaluationCriterias.Select(ec => ec.Comment).Where(c => !string.IsNullOrEmpty(c)))
                              : "No comments" // Default comment if no EvaluationCriteria comments exist
                })
                .ToList();

            // Return the view with the evaluations
            return View(evaluations);
        }

        public IActionResult Create()
        {
            // Fetch available OJT and Criteria
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");

            ViewData["CriteriaList"] = _context.Criteria
                .Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.CriteriaId,
                    CriteriaName = c.CriteriaName,
                    SubCriteriaList = _context.SubCriteria
                        .Where(sc => sc.CriteriaId == c.CriteriaId)
                        .Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description
                        }).ToList()
                }).ToList();

            // Create a new EvaluationCriteriaViewModel instance and pass it to the view
            return View(new EvaluationCriteriaViewModel
            {
                OjtList = _context.Ojt.Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToList(),
                CriteriaList = ViewData["CriteriaList"] as List<CriteriaViewModel>
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvaluationCriteriaViewModel viewModel)
        {
            if (viewModel.CriteriaList == null)
            {
                var criteria = _context.Criteria.ToList();
                viewModel.CriteriaList = criteria.Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.CriteriaId,
                    CriteriaName = c.CriteriaName,
                    SubCriteriaList = _context.SubCriteria
                        .Where(sc => sc.CriteriaId == c.CriteriaId)
                        .Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description
                        }).ToList()
                }).ToList();
            }

            // Validate the model state
            if (!ModelState.IsValid)
            {
                // Repopulate available OJTs in case of form validation failure
                viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToList();

                return View(viewModel); // Return the view with the current viewModel
            }

            // Process evaluation criteria
            var evaluations = new List<Evaluation>();
            var evaluationCriteriaList = new List<EvaluationCriteria>();

            foreach (var criteria in viewModel.CriteriaList)
            {
                float totalScore = 0;
                int count = 0;

                foreach (var subCriteria in criteria.SubCriteriaList)
                {
                    // Extract selected score for each sub-criteria
                    var score = Request.Form[$"Score_{subCriteria.SubCriteriaId}"];
                    if (!string.IsNullOrEmpty(score))
                    {
                        int parsedScore = Convert.ToInt32(score);
                        totalScore += parsedScore;
                        count++;

                        var evaluation = new Evaluation
                        {
                            OjtId = viewModel.OjtId,
                            SubCriteriaId = subCriteria.SubCriteriaId,
                            Score = parsedScore
                        };

                        _context.Evaluations.Add(evaluation);
                        await _context.SaveChangesAsync();  // Save the evaluation to generate EvaluationId

                        evaluations.Add(evaluation);
                    }
                }

                if (count > 0)
                {
                    float average = totalScore / count;

                    // Use the most recent evaluation's ID for the EvaluationCriteria
                    evaluationCriteriaList.Add(new EvaluationCriteria
                    {
                        EvaluationId = evaluations.LastOrDefault()?.EvaluationId ?? 0, // Ensure EvaluationId is set
                        CriteriaId = criteria.CriteriaId,
                        Average = average,
                        Comment = viewModel.Comment
                    });
                }
            }

            // Save the evaluation criteria
            _context.EvaluationCriteria.AddRange(evaluationCriteriaList);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }

}

