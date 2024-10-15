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
            var evaluations = _context.Evaluations
                .Include(e => e.Ojt)
                .Include(e => e.SubCriteria)
                    .ThenInclude(sc => sc.Criteria)
                    .ThenInclude(ec => ec.EvaluationCriterias)
                .Select(e => new EvaluationCriteriaViewModel
                {
                    EvaluationCriteriaId = e.EvaluationId,
                    EvaluationId = e.EvaluationId,
                    OjtId = e.OjtId,
                    FullName = e.Ojt.FullName,
                    Score = e.Score,
                    // Join all non-empty comments into a single string
                    Comment = string.Join(", ", e.EvaluationCriterias.Select(ec => ec.Comment).Where(c => !string.IsNullOrEmpty(c))) ?? "No comment", // Ensure comments are set here
                    Average = e.EvaluationCriterias.FirstOrDefault().Average ?? 0, // Fetch the first average, or 0 if null
                    CriteriaName = e.SubCriteria.Criteria.CriteriaName,
                    Description = e.SubCriteria.Description
                })
                .ToList();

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

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Fetch evaluation details from the database
            var evaluation = await _context.Evaluations
                .Include(e => e.Ojt)
                .Include(e => e.EvaluationCriterias)
                    .ThenInclude(ec => ec.SubCriteria)
                        .ThenInclude(sc => sc.Criteria)
                .FirstOrDefaultAsync(e => e.EvaluationId == id);

            if (evaluation == null)
            {
                return NotFound();
            }

            // Map the evaluation data to the ViewModel
            var viewModel = new EvaluationCriteriaViewModel
            {
                EvaluationCriteriaId = evaluation.EvaluationId,
                EvaluationId = evaluation.EvaluationId,
                OjtId = evaluation.OjtId,
                FullName = evaluation.Ojt?.FullName,
                Score = evaluation.Score ?? 0,
                OjtList = _context.Ojt.Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToList(),
                CriteriaList = evaluation.EvaluationCriterias.Select(ec => new CriteriaViewModel
                {
                    CriteriaId = ec.CriteriaId ?? 0,
                    CriteriaName = ec.Criteria?.CriteriaName ?? "No Criteria",
                    Comment = ec.Comment,
                    Average = ec.Average,
                    // Ensure you correctly assign the score here if it exists in EvaluationCriteria
                   
                    SubCriteriaList = ec.SubCriteria.Select(sc => new SubCriteriaViewModel
                    {
                        SubCriteriaId = sc.SubCriteriaId,
                        Description = sc.Description ?? "No Description"
                    }).ToList()
                }).ToList(),
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EvaluationCriteriaViewModel viewModel)
        {
            if (id != viewModel.EvaluationCriteriaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Fetch the evaluation to update
                var evaluation = await _context.Evaluations
                    .Include(e => e.EvaluationCriterias)
                        .ThenInclude(ec => ec.SubCriteria)
                    .FirstOrDefaultAsync(e => e.EvaluationId == id);

                if (evaluation == null)
                {
                    return NotFound();
                }

                // Update the Evaluation's Score
                evaluation.Score = viewModel.Score ?? evaluation.Score;

                foreach (var ec in evaluation.EvaluationCriterias)
                {
                    var criteriaFromViewModel = viewModel.CriteriaList
                        .FirstOrDefault(c => c.CriteriaId == ec.CriteriaId);

                    if (criteriaFromViewModel != null)
                    {
                        // Update the comment for the specific EvaluationCriteria
                        ec.Comment = criteriaFromViewModel.Comment;

                        // Update the description for each SubCriteria
                        foreach (var sc in ec.SubCriteria)
                        {
                            var subCriteriaFromViewModel = criteriaFromViewModel.SubCriteriaList
                                .FirstOrDefault(svm => svm.SubCriteriaId == sc.SubCriteriaId);

                            if (subCriteriaFromViewModel != null)
                            {
                                sc.Description = subCriteriaFromViewModel.Description;
                            }
                        }
                    }
                }

                _context.Update(evaluation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Reload necessary data for the form in case of validation failure
            viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
            {
                Value = o.OjtId.ToString(),
                Text = o.FullName
            }).ToList();

            return View(viewModel);
        }



        // Check if Evaluation exists by ID
        private bool EvaluationExists(int id)
        {
            return _context.Evaluations.Any(e => e.EvaluationId == id);
        }



    }

}

