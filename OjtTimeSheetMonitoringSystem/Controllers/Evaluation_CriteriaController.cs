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


        // GET: EvaluationCriteria
        public async Task<IActionResult> Index()
        {
            // Fetch evaluation criteria including criteria, sub-criteria, and evaluations
            var evaluationCriteriaList = await _context.EvaluationCriteria
                .Include(ec => ec.Criteria)
                    .ThenInclude(c => c.SubCriteria)
                .Include(ec => ec.Evaluation)
                    .ThenInclude(e => e.Ojt)
                .ToListAsync();

            // Transform data into view models
            var viewModelList = evaluationCriteriaList
                .GroupBy(ec => ec.Evaluation.Ojt.FullName)
                .Select(group => new EvaluationCriteriaViewModel
                {
                    FullName = group.Key,
                    CriteriaList = group.Select(ec => new CriteriaViewModel
                    {
                        CriteriaId = ec.CriteriaId ?? 0,
                        CriteriaName = ec.Criteria?.CriteriaName,
                        SubCriteriaList = ec.Criteria?.SubCriteria.Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description,
                            SubCriteriaScore = sc.Score
                        }).ToList() ?? new List<SubCriteriaViewModel>(),
                        // Capture comment for each criterion if needed
                        Comment = ec.Comment // Adjust if there's a way to store criterion-specific comments
                    }).ToList(),
                    // If you have specific comments for the overall evaluation
                    Comment = group.FirstOrDefault()?.Comment,
                    // Calculate the average for the group
                    Average = group.Average(ec => ec.Average) // Ensure this average is calculated correctly
                }).ToList();

            return View(viewModelList);
        }




        // GET: EvaluationCriteria/Create
        public async Task<IActionResult> Create()
        {
            var ojtList = await _context.Ojt
                .OrderBy(o => o.FullName)
                .Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                })
                .ToListAsync();

            var criteriaList = await _context.Criteria
                .Include(c => c.SubCriteria)
                .AsNoTracking()
                .Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.CriteriaId,
                    CriteriaName = c.CriteriaName,
                    SubCriteriaList = c.SubCriteria.Select(sc => new SubCriteriaViewModel
                    {
                        SubCriteriaId = sc.SubCriteriaId,
                        Description = sc.Description,
                        SubCriteriaScore = null // Initialize the score as null
                    }).ToList()
                }).ToListAsync();

            var viewModel = new EvaluationCriteriaViewModel
            {
                OjtList = ojtList,
                CriteriaList = criteriaList
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvaluationCriteriaViewModel viewModel)
        {
            // Always repopulate OJT List on submission
            viewModel.OjtList = await _context.Ojt
                .OrderBy(o => o.FullName)
                .Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToListAsync();

            // Check if CriteriaList is null or empty and repopulate it
            if (viewModel.CriteriaList == null || !viewModel.CriteriaList.Any())
            {
                viewModel.CriteriaList = await _context.Criteria
                    .Include(c => c.SubCriteria)
                    .AsNoTracking()
                    .Select(c => new CriteriaViewModel
                    {
                        CriteriaId = c.CriteriaId,
                        CriteriaName = c.CriteriaName,
                        SubCriteriaList = c.SubCriteria.Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description,
                            SubCriteriaScore = null // Initialize the score as null
                        }).ToList()
                    }).ToListAsync();
            }

            // Ensure that the model state is valid
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            // Create a new Evaluation object
            var evaluation = new Evaluation
            {
                OjtId = viewModel.OjtId.GetValueOrDefault(),
                OverAllAverage = viewModel.OverAllAverage
            };

            var evaluationCriteriaList = new List<EvaluationCriteria>();
            float totalOverallScore = 0;
            int totalCriteriaCount = 0;

            // Loop through each criterion in the view model
            foreach (var criteria in viewModel.CriteriaList)
            {
                float totalScore = 0;
                int subCriteriaCount = 0;

                // Process each sub-criteria within the criterion
                foreach (var subCriteria in criteria.SubCriteriaList)
                {
                    var scoreString = Request.Form[$"SubCriteriaScore_{subCriteria.SubCriteriaId}"];
                    if (!string.IsNullOrEmpty(scoreString) && int.TryParse(scoreString, out int score))
                    {
                        totalScore += score; // Add score for the current sub-criteria
                        subCriteriaCount++;  // Increment sub-criteria count

                        // Check if the SubCriteria exists
                        var subCriteriaToUpdate = await _context.SubCriteria
                            .FirstOrDefaultAsync(sc => sc.SubCriteriaId == subCriteria.SubCriteriaId);

                        if (subCriteriaToUpdate != null)
                        {
                            // Update the score in the sub-criteria
                            subCriteriaToUpdate.Score = score;
                            _context.Update(subCriteriaToUpdate);
                        }
                        else
                        {
                            ModelState.AddModelError("", $"Sub-Criteria with ID {subCriteria.SubCriteriaId} does not exist.");
                            return View(viewModel);
                        }
                    }
                    else
                    {
                        // Invalid score or missing score, return error
                        ModelState.AddModelError("", $"Please rate all sub-criteria for {criteria.CriteriaName}.");
                        return View(viewModel);
                    }
                }

                if (subCriteriaCount > 0)
                {
                    // Calculate the average score for this criterion
                    float average = totalScore / subCriteriaCount;
                    totalOverallScore += average;
                    totalCriteriaCount++;

                    // Add the current evaluation criteria to the list
                    evaluationCriteriaList.Add(new EvaluationCriteria
                    {
                        CriteriaId = criteria.CriteriaId,
                        SubCriteriaId = viewModel.SubCriteriaId,
                        Average = average,
                        TotalScore = (int)totalScore,
                        Comment = viewModel.Comment // Add any comments from the form
                    });
                }
                else
                {
                    // No sub-criteria were rated, return error
                    ModelState.AddModelError("", $"No valid sub-criteria found for {criteria.CriteriaName}.");
                    return View(viewModel);
                }
            }

            // Calculate the overall average score for the evaluation
            if (totalCriteriaCount > 0)
            {
                evaluation.OverAllAverage = totalOverallScore / totalCriteriaCount;
            }
            else
            {
                ModelState.AddModelError("", "Please provide ratings for all criteria.");
                return View(viewModel); // Return with errors
            }

            // Save the evaluation
            _context.Evaluation.Add(evaluation);
            await _context.SaveChangesAsync();

            // Assign the EvaluationId to the criteria and save them
            foreach (var evalCriteria in evaluationCriteriaList)
            {
                evalCriteria.EvaluationId = evaluation.EvaluationId;
                _context.EvaluationCriteria.Add(evalCriteria);
            }

            await _context.SaveChangesAsync(); // Save all criteria

            // Redirect to the Index action after successful creation
            return RedirectToAction(nameof(Index));
        }

    }
}
