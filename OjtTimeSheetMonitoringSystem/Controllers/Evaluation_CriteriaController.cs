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
                    EvaluationCriteriaId = e.EvaluationCriterias.FirstOrDefault() != null ? e.EvaluationCriterias.FirstOrDefault().EvaluationCriteriaId : 0,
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


        //public async Task<IActionResult> Edit(int id)
        //{
        //    // Fetch the existing evaluation criteria based on the EvaluationCriteriaId
        //    var evaluationCriteria = await _context.EvaluationCriteria
        //        .Include(ec => ec.Criteria)
        //        .Include(c => c.SubCriteria) // Ensure Criteria has a SubCriteria navigation property
        //        .Include(ec => ec.Evaluation)
        //        .ThenInclude(e => e.Ojt)
        //        .FirstOrDefaultAsync(ec => ec.EvaluationCriteriaId == id);

        //    if (evaluationCriteria == null)
        //    {
        //        return NotFound();
        //    }

        //    // Fetch available OJT and Criteria with Sub-Criteria
        //    var ojtList = new SelectList(_context.Ojt, "OjtId", "FullName", evaluationCriteria.Evaluation.OjtId);

        //    var criteriaList = _context.Criteria
        //        .Select(c => new CriteriaViewModel
        //        {
        //            CriteriaId = c.CriteriaId,
        //            CriteriaName = c.CriteriaName,
        //            SubCriteriaList = _context.SubCriteria
        //                .Where(sc => sc.CriteriaId == c.CriteriaId)
        //                .Select(sc => new SubCriteriaViewModel
        //                {
        //                    SubCriteriaId = sc.SubCriteriaId,
        //                    Description = sc.Description,
        //                    // Set the existing score from the evaluation data
        //                    Score = _context.Evaluations
        //                    .Where(e => e.SubCriteriaId == sc.SubCriteriaId && e.EvaluationId == evaluationCriteria.EvaluationId)
        //                    .Select(e => e.Score)
        //                    .FirstOrDefault()

        //                }).ToList()
        //        }).ToList();

        //    // Populate the view model
        //    var viewModel = new EvaluationCriteriaViewModel
        //    {
        //        EvaluationCriteriaId = evaluationCriteria.EvaluationCriteriaId, // Use EvaluationCriteriaId
        //        OjtId = evaluationCriteria.Evaluation.OjtId,
        //        OjtList = ojtList,
        //        CriteriaList = criteriaList,
        //        Comment = evaluationCriteria.Comment // Assuming there's a comment field

        //    };

        //    return View(viewModel);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, EvaluationCriteriaViewModel viewModel)
        //{
        //    if (id != viewModel.EvaluationCriteriaId)
        //    {
        //        return BadRequest();
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        // Repopulate the OJT list in case of validation errors
        //        viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
        //        {
        //            Value = o.OjtId.ToString(),
        //            Text = o.FullName
        //        }).ToList();

        //        return View(viewModel); // Return the view with validation errors
        //    }

        //    // Fetch the existing evaluation criteria and evaluations to update
        //    var evaluationCriteriaToUpdate = await _context.EvaluationCriteria
        //        .Include(ec => ec.Evaluation)
        //        .Where(ec => ec.EvaluationCriteriaId == id)
        //        .FirstOrDefaultAsync();

        //    if (evaluationCriteriaToUpdate == null)
        //    {
        //        return NotFound();
        //    }

        //    // Fetch the evaluations related to this EvaluationCriteriaId using `CriteriaId`
        //    // Fetch the evaluations related to this EvaluationCriteriaId using `SubCriteriaId`
        //    var evaluationsToUpdate = await _context.Evaluations
        //        .Where(e => viewModel.CriteriaList
        //            .Any(c => c.SubCriteriaList.Any(sc => sc.SubCriteriaId == e.SubCriteriaId)))
        //        .ToListAsync();

        //    var evaluationCriteriaList = new List<EvaluationCriteria>();

        //    foreach (var criteria in viewModel.CriteriaList)
        //    {
        //        float totalScore = 0;
        //        int count = 0;

        //        foreach (var subCriteria in criteria.SubCriteriaList)
        //        {
        //            var scoreString = Request.Form[$"Score_{subCriteria.SubCriteriaId}"];
        //            if (!string.IsNullOrEmpty(scoreString) && int.TryParse(scoreString, out int score))
        //            {
        //                totalScore += score;
        //                count++;

        //                // Find the existing evaluation to update
        //                var evaluationToUpdate = evaluationsToUpdate
        //                    .FirstOrDefault(e => e.SubCriteriaId == subCriteria.SubCriteriaId);

        //                if (evaluationToUpdate != null)
        //                {
        //                    // Update the existing evaluation
        //                    evaluationToUpdate.Score = score;
        //                }
        //            }
        //        }

        //        if (count > 0)
        //        {
        //            float average = totalScore / count;

        //            evaluationCriteriaList.Add(new EvaluationCriteria
        //            {
        //                EvaluationCriteriaId = id, // Use EvaluationCriteriaId
        //                CriteriaId = criteria.CriteriaId,
        //                SubCriteriaId = criteria.SubCriteriaList.FirstOrDefault()?.SubCriteriaId ?? 0,
        //                Average = average,
        //                Comment = viewModel.Comment,
        //                TotalScore = (int)totalScore
        //            });
        //        }
        //    }

        //    try
        //    {
        //        // Save the updated evaluations
        //        _context.Evaluations.UpdateRange(evaluationsToUpdate);
        //        await _context.SaveChangesAsync();

        //        // Update evaluation criteria
        //        _context.EvaluationCriteria.UpdateRange(evaluationCriteriaList);
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!EvaluationCriteriaExists(viewModel.EvaluationCriteriaId))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return RedirectToAction(nameof(Index)); // Redirect after successful update
        //}

        //private bool EvaluationCriteriaExists(int id)
        //{
        //    return _context.EvaluationCriteria.Any(ec => ec.EvaluationCriteriaId == id);
        //}



    }

}

 