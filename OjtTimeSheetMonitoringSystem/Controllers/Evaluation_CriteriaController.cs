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
                .Include(ec => ec.SubCriteriaScore) // Include the related SubCriteriaScore entries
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
                        CriteriaName = ec.Criteria?.CriteriaName ?? "N/A",
                        SubCriteriaList = ec.Criteria?.SubCriteria.Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description,
                            // Fetch scores from the SubCriteriaScore model for this specific SubCriteria and EvaluationCriteria
                            SubCriteriaScores = ec.SubCriteriaScore
                                .Where(score => score.SubCriteriaId == sc.SubCriteriaId)
                                .Select(score => new SubCriteriaScoreViewModel
                                {
                                    SubCriteriaScoreId = score.SubCriteriaScoreId,
                                    EvaluationCriteriaId = score.EvaluationCriteriaId ?? 0,
                                    SubCriteriaId = score.SubCriteriaId ?? 0,
                                    Score = score.Score ?? 0
                                }).ToList()
                        }).ToList() ?? new List<SubCriteriaViewModel>(),
                        // Capture comment for each criterion if needed
                        Comment = ec.Comment ?? "No comment" // Adjust if there's a way to store criterion-specific comments
                    }).ToList(),
                    // If you have specific comments for the overall evaluation
                    Comment = group.FirstOrDefault()?.Comment ?? "No comment",
                    // Calculate the average for the group
                    Average = group.Average(ec => ec.Average ?? 0) // Ensure this average is calculated correctly
                }).ToList();

            return View(viewModelList);
        }



        // GET: Create Evaluation
        public async Task<IActionResult> Create()
        {
            // Fetch OJT list (OJT students)
            var ojtList = await _context.Ojt
                .OrderBy(o => o.FullName)
                .Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                })
                .ToListAsync();

            // Fetch criteria and their respective sub-criteria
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
                        SubCriteriaScores = new List<SubCriteriaScoreViewModel> // Initialize empty score list
                        {
                    new SubCriteriaScoreViewModel
                    {
                        SubCriteriaId = sc.SubCriteriaId,
                        Score = null // Score will be input by the user
                    }
                        }
                    }).ToList()
                }).ToListAsync();

            // Prepare the view model for the view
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
            // Repopulate OJT List on submission
            viewModel.OjtList = await _context.Ojt
                .OrderBy(o => o.FullName)
                .Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToListAsync();

            // Ensure the CriteriaList is populated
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
                        }).ToList()
                    }).ToListAsync();
            }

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

            _context.Evaluation.Add(evaluation);
            await _context.SaveChangesAsync(); // Save Evaluation first to get the EvaluationId

            var evaluationCriteriaList = new List<EvaluationCriteria>();
            float totalOverallScore = 0;
            int totalCriteriaCount = 0;

            // Loop through each criterion in the view model
            foreach (var criteria in viewModel.CriteriaList)
            {
                float totalScore = 0;
                int subCriteriaCount = 0;

                // Create a new EvaluationCriteria entry for this criterion
                var evaluationCriteria = new EvaluationCriteria
                {
                    CriteriaId = criteria.CriteriaId,
                    EvaluationId = evaluation.EvaluationId, // Associate with the saved evaluation
                    Average = 0, // Placeholder for average
                    TotalScore = 0, // Placeholder for total score
                    Comment = viewModel.Comment // Assign the comment
                };

                // Add the EvaluationCriteria entry to the context first
                _context.EvaluationCriteria.Add(evaluationCriteria);
                await _context.SaveChangesAsync(); // Save this entry to generate its ID

                foreach (var subCriteria in criteria.SubCriteriaList)
                {
                    // Retrieve score from the form input for each sub-criteria
                    var scoreString = Request.Form[$"SubCriteriaScore_{subCriteria.SubCriteriaId}"];
                    if (!string.IsNullOrEmpty(scoreString) && int.TryParse(scoreString, out int score))
                    {
                        totalScore += score;
                        subCriteriaCount++;

                        // Create a new SubCriteriaScore entry
                        var subCriteriaScore = new SubCriteriaScore
                        {
                            SubCriteriaId = subCriteria.SubCriteriaId,
                            Score = score,
                            EvaluationCriteriaId = evaluationCriteria.EvaluationCriteriaId // Now it can be assigned correctly
                        };

                        // Add the SubCriteriaScore entry to the context
                        _context.SubCriteriaScore.Add(subCriteriaScore);
                    }
                    else
                    {
                        // Invalid or missing score, return error message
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

                    // Update the average for the criterion
                    evaluationCriteria.Average = average;
                    evaluationCriteria.TotalScore = (int)totalScore; // Update total score
                }
            }

            if (totalCriteriaCount > 0)
            {
                evaluation.OverAllAverage = totalOverallScore / totalCriteriaCount;
            }
            else
            {
                ModelState.AddModelError("", "Please provide ratings for all criteria.");
                return View(viewModel);
            }

            // Save all entries in one go
            await _context.SaveChangesAsync();

            // Redirect to the Index action after successful creation
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            // Fetch the evaluation criteria by ID
            var evaluationCriteria = await _context.EvaluationCriteria
                .Include(ec => ec.Criteria)
                .Include(ec => ec.SubCriteriaScore) // Include sub-criteria scores
                .FirstOrDefaultAsync(ec => ec.EvaluationCriteriaId == id);

            if (evaluationCriteria == null)
            {
                return NotFound();
            }

            // Prepare the view model
            var viewModel = new EvaluationCriteriaViewModel
            {
                EvaluationCriteriaId = evaluationCriteria.EvaluationCriteriaId,
                OjtId = evaluationCriteria.Evaluation?.OjtId, // Use null-conditional operator
                CriteriaList = new List<CriteriaViewModel>
        {
            new CriteriaViewModel
            {
                CriteriaId = evaluationCriteria.CriteriaId.Value,
                CriteriaName = evaluationCriteria.Criteria.CriteriaName,
                SubCriteriaList = evaluationCriteria.SubCriteriaScore.Select(sc => new SubCriteriaViewModel
                {
                    SubCriteriaId = sc.SubCriteriaId.Value,
                    Description = sc.SubCriteria.Description,
                    SubCriteriaScores = new List<SubCriteriaScoreViewModel>
                    {
                        new SubCriteriaScoreViewModel
                        {
                            SubCriteriaScoreId = sc.SubCriteriaScoreId,
                            SubCriteriaId = sc.SubCriteriaId,
                            Score = sc.Score // This should already be an int or int?
                        }
                    }
                }).ToList()
            }
        },
                Comment = evaluationCriteria.Comment
            };

            // Populate OJT list
            viewModel.OjtList = await _context.Ojt
                .OrderBy(o => o.FullName)
                .Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToListAsync();

            return View(viewModel);
        }



    }
}
