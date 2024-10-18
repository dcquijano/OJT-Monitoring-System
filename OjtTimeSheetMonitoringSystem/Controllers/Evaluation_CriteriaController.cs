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
                .Include(e => e.EvaluationCriterias) // Include related EvaluationCriterias
                .Select(e => new EvaluationCriteriaViewModel
                {
                    // Populate Evaluation-specific fields
                    EvaluationCriteriaId = e.EvaluationId, // Safely get first EvaluationCriteriaId
                    EvaluationId = e.EvaluationId,
                    OjtId = e.OjtId,
                    FullName = e.Ojt.FullName,

                    // Use the Score directly from the Evaluation model
                    Score = e.Score ?? 0, // Use the score from Evaluation and default to 0 if null

                    // Join all non-empty comments into a single string
                    Comment = string.Join(", ", e.EvaluationCriterias
                                                .Select(ec => ec.Comment)
                                                .Where(c => !string.IsNullOrEmpty(c))) ?? "No comment",

                    // Fetch the first average, or 0 if none exists
                    Average = e.EvaluationCriterias.FirstOrDefault().Average ?? 0, // Fetch the first average, or 0 if null

                    // Populate Criteria and SubCriteria fields
                    CriteriaId = e.SubCriteria.CriteriaId,
                    CriteriaName = e.SubCriteria.Criteria.CriteriaName,
                    SubCriteriaId = e.SubCriteriaId,
                    Description = e.SubCriteria.Description,

                    // Load related Criteria data
                    CriteriaList = e.SubCriteria.Criteria.SubCriterias.Select(sc => new CriteriaViewModel
                    {
                        CriteriaId = sc.CriteriaId.Value,
                        CriteriaName = sc.Criteria.CriteriaName,
                        Description = sc.Description
                    }).ToList(),

                    // Load related SubCriteria data into SubCriteriaViewModels
                    SubCriteriaViewModels = e.SubCriteria.Criteria.SubCriterias.Select(sc => new SubCriteriaViewModel
                    {
                        SubCriteriaId = sc.SubCriteriaId,
                        Description = sc.Description,
                        CriteriaId = sc.CriteriaId,
                        CriteriaName = sc.Criteria.CriteriaName
                    }).ToList(),

                    // Load related EvaluationCriteria data
                    EvaluationCriteriaList = e.EvaluationCriterias.Select(ec => new EvaluationCriteriaViewModel
                    {
                        EvaluationCriteriaId = ec.EvaluationCriteriaId,
                        Comment = ec.Comment,
                        Average = ec.Average,
                        TotalScore = ec.TotalScore
                    }).ToList()
                })
                .ToList();

            // Populate dropdowns if needed
            ViewBag.OjtList = new SelectList(_context.Ojt, "OjtId", "FullName");
            ViewBag.CriteriaSelectList = new SelectList(_context.Criterias, "CriteriaId", "CriteriaName");
            ViewBag.SubCriteriaSelectList = new SelectList(_context.SubCriterias, "SubCriteriaId", "Description");

            return View(evaluations);
        }

        public IActionResult Create()
        {
            // Fetch available OJT and Criteria with Sub-Criteria
            var ojtList = new SelectList(_context.Ojt, "OjtId", "FullName");

            var criteriaList = _context.Criteria
                .Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.CriteriaId,
                    CriteriaName = c.CriteriaName,
                    SubCriteriaList = _context.SubCriteria
                        .Where(sc => sc.CriteriaId == c.CriteriaId)
                        .Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description,
                            // You can optionally set a default score for new entries if needed
                            Score = null // Set to null or any default value, e.g., 1 if you want to pre-fill scores
                        }).ToList()
                }).ToList();

            // Create a new EvaluationCriteriaViewModel instance and pass it to the view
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
            if (viewModel.CriteriaList == null)
            {
                // Re-populate the CriteriaList if it's null during form submission
                viewModel.CriteriaList = _context.Criteria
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
            }

            // Ensure the model state is valid before proceeding
            if (!ModelState.IsValid)
            {
                // Repopulate OJT List
                viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToList();

                return View(viewModel); // Return the view with the current viewModel if validation fails
            }

            // Process the evaluation criteria and save evaluations
            var evaluations = new List<Evaluation>();
            var evaluationCriteriaList = new List<EvaluationCriteria>();

            foreach (var criteria in viewModel.CriteriaList)
            {
                float totalScore = 0;
                int count = 0;

                foreach (var subCriteria in criteria.SubCriteriaList)
                {
                    // Extract the score for each sub-criteria from the form
                    var scoreString = Request.Form[$"Score_{subCriteria.SubCriteriaId}"];
                    if (!string.IsNullOrEmpty(scoreString) && int.TryParse(scoreString, out int score))
                    {
                        totalScore += score;
                        count++;

                        // Create a new Evaluation entity
                        var evaluation = new Evaluation
                        {
                            OjtId = viewModel.OjtId,
                            SubCriteriaId = subCriteria.SubCriteriaId, // Ensure SubCriteriaId is set
                            Score = score
                        };

                        // Add the evaluation to the context
                        _context.Evaluations.Add(evaluation);
                        await _context.SaveChangesAsync(); // Save to generate the EvaluationId

                        evaluations.Add(evaluation);
                    }
                }

                if (count > 0)
                {
                    float average = totalScore / count;

                    // Use the last evaluation's ID for the EvaluationCriteria
                    evaluationCriteriaList.Add(new EvaluationCriteria
                    {
                        EvaluationId = evaluations.LastOrDefault()?.EvaluationId ?? 0,
                        CriteriaId = criteria.CriteriaId,
                        SubCriteriaId = criteria.SubCriteriaList.FirstOrDefault()?.SubCriteriaId ?? 0, // Ensure SubCriteriaId is set
                        Average = average,
                        Comment = viewModel.Comment,
                        TotalScore = (int)totalScore // Add total score for the evaluation criteria
                    });
                }
            }

            // Save the evaluation criteria
            _context.EvaluationCriteria.AddRange(evaluationCriteriaList);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index)); // Redirect to Index after successful creation
        }


        //// GET: EvaluationCriterias/Edit/5
        //[HttpGet]
        //public IActionResult Edit(int id)
        //{
        //    // Fetch the evaluation by ID and include necessary related data
        //    var evaluation = _context.Evaluations
        //        .Include(e => e.Ojt)
        //        .Include(e => e.EvaluationCriterias)
        //            .ThenInclude(ec => ec.SubCriteria)
        //        .FirstOrDefault(e => e.EvaluationId == id);

        //    if (evaluation == null)
        //    {
        //        return NotFound();
        //    }

        //    // Prepare the view model with evaluation data
        //    var viewModel = new EvaluationCriteriaViewModel
        //    {
        //        EvaluationId = evaluation.EvaluationId,
        //        OjtId = evaluation.OjtId,
        //        FullName = evaluation.Ojt != null ? evaluation.Ojt.FullName : string.Empty,
        //        Score = evaluation.Score,  // Overall score from Evaluation
        //        Comment = string.Join("; ", evaluation.EvaluationCriterias
        //            .Where(ec => !string.IsNullOrEmpty(ec.Comment))
        //            .Select(ec => ec.Comment)),

        //        // Populate Criteria and Sub-Criteria
        //        CriteriaList = _context.Criteria
        //            .Select(c => new CriteriaViewModel
        //            {
        //                CriteriaId = c.CriteriaId,
        //                CriteriaName = c.CriteriaName,
        //                SubCriteriaList = _context.SubCriteria
        //                    .Where(sc => sc.CriteriaId == c.CriteriaId)
        //                    .Select(sc => new SubCriteriaViewModel
        //                    {
        //                        SubCriteriaId = sc.SubCriteriaId,
        //                        Description = sc.Description,
        //                        Score = evaluation.EvaluationCriterias
        //                            .Where(ec => ec.SubCriteriaId == sc.SubCriteriaId)
        //                            .Select(ec => ec.Score)
        //                            .FirstOrDefault() // Will return 0 if no score found
        //                    }).ToList()
        //            }).ToList()
        //    };

        //    // Calculate the average score for each criteria
        //    foreach (var criteria in viewModel.CriteriaList)
        //    {
        //        var scoreList = criteria.SubCriteriaList.Select(sc => sc.Score).ToList();
        //        criteria.Average = scoreList.Any()
        //            ? (float)(scoreList.Average(s => (double?)s) ?? 0)
        //            : 0; // Default to 0 if no scores available
        //    }

        //    // Populate OJT dropdown for editing
        //    viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
        //    {
        //        Value = o.OjtId.ToString(),
        //        Text = o.FullName
        //    }).ToList();

        //    return View(viewModel);
        //}

        //// POST: EvaluationCriterias/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, EvaluationCriteriaViewModel viewModel)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        // Re-populate dropdowns if form validation fails
        //        viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
        //        {
        //            Value = o.OjtId.ToString(),
        //            Text = o.FullName
        //        }).ToList();

        //        viewModel.CriteriaList = _context.Criteria.Select(c => new CriteriaViewModel
        //        {
        //            CriteriaId = c.CriteriaId,
        //            CriteriaName = c.CriteriaName,
        //            SubCriteriaList = _context.SubCriteria
        //                .Where(sc => sc.CriteriaId == c.CriteriaId)
        //                .Select(sc => new SubCriteriaViewModel
        //                {
        //                    SubCriteriaId = sc.SubCriteriaId,
        //                    Description = sc.Description
        //                }).ToList()
        //        }).ToList();

        //        return View(viewModel); // Return the form with the current data and validation messages
        //    }

        //    // Fetch the existing evaluation from the database
        //    var existingEvaluation = await _context.Evaluations
        //        .Include(e => e.EvaluationCriterias)
        //        .ThenInclude(ec => ec.SubCriteria)
        //        .FirstOrDefaultAsync(e => e.EvaluationId == id);

        //    if (existingEvaluation == null)
        //    {
        //        return NotFound();
        //    }

        //    // Update the evaluation data
        //    existingEvaluation.OjtId = viewModel.OjtId;
        //    existingEvaluation.Score = viewModel.Score; // Overall score from the view model

        //    // Update Evaluation Criteria and Sub-Criteria
        //    foreach (var criteria in viewModel.CriteriaList)
        //    {
        //        foreach (var subCriteria in criteria.SubCriteriaList)
        //        {
        //            // Fetch the score from the form for each sub-criteria
        //            var scoreString = Request.Form[$"Score_{subCriteria.SubCriteriaId}"];
        //            if (!string.IsNullOrEmpty(scoreString) && int.TryParse(scoreString, out int score))
        //            {
        //                // Fetch the existing EvaluationCriteria
        //                var evaluationCriteria = existingEvaluation.EvaluationCriterias
        //                    .FirstOrDefault(ec => ec.SubCriteriaId == subCriteria.SubCriteriaId);

        //                if (evaluationCriteria != null)
        //                {
        //                    // Update the EvaluationCriteria fields
        //                    evaluationCriteria.Score = score; // Update the score
        //                    evaluationCriteria.Comment = viewModel.Comment; // Update Comment
        //                }
        //            }
        //        }
        //    }

        //    // Calculate the new average based on updated scores
        //    if (existingEvaluation.EvaluationCriterias.Any())
        //    {
        //        float totalScore = existingEvaluation.EvaluationCriterias.Sum(ec => ec.Score ?? 0); // Handle null scores
        //        int count = existingEvaluation.EvaluationCriterias.Count(ec => ec.Score.HasValue); // Count non-null scores
        //        existingEvaluation.Average = count > 0 ? (float)(totalScore / count) : 0; // Update average
        //    }

        //    // Save the changes to the database
        //    _context.Update(existingEvaluation);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction(nameof(Index)); // Redirect to the index page after successful update
        //}



    }

}

