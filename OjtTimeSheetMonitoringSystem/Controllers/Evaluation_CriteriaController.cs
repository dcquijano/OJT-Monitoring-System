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
                .Include(e => e.Sub_Criteria)
                    .ThenInclude(sc => sc.Criteria)
                .Include(e => e.EvaluationCriterias)
                .Include(e => e.Ojt) // Ensure Ojt is included
                .Select(e => new EvaluationCriteriaViewModel
                {
                    EvaluationId = e.EvaluationId,
                    OjtId = e.OjtId,
                    FullName = e.Ojt.FullName, // Assuming the Ojt entity has a Name property
                    Sub_CriteriaId = e.Sub_CriteriaId,
                    Description = e.Sub_Criteria.Description,
                    CriteriaId = e.Sub_Criteria.CriteriaId,
                    CriteriaName = e.Sub_Criteria.Criteria.CriteriaName,
                    EvaluationDate = e.EvaluationCriterias
                        .OrderBy(ec => ec.EvaluationDate)
                        .Select(ec => ec.EvaluationDate)
                        .FirstOrDefault(),
                    Score = e.Score,
                    Average = e.EvaluationCriterias
                        .Select(ec => ec.Average)
                        .FirstOrDefault(),
                    Comment = e.EvaluationCriterias
                        .Select(ec => ec.Comment)
                        .FirstOrDefault(),
                })
                .ToList();

            return View(evaluations);
        }

        public IActionResult Create()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            ViewData["CriteriaList"] = _context.Criteria
                .Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.CriteriaId,
                    CriteriaName = c.CriteriaName,
                    SubCriteriaList = _context.Sub_Criteria
                        .Where(sc => sc.CriteriaId == c.CriteriaId)
                        .Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.Sub_CriteriaId,
                            Description = sc.Description
                        }).ToList()
                }).ToList();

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
            // Check if CriteriaList is null and populate if necessary
            if (viewModel.CriteriaList == null)
            {
                var criteria = _context.Criteria.ToList();

                viewModel.CriteriaList = criteria.Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.CriteriaId,
                    CriteriaName = c.CriteriaName,
                    SubCriteriaList = _context.Sub_Criteria
                        .Where(sc => sc.CriteriaId == c.CriteriaId)
                        .Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.Sub_CriteriaId,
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
            var evaluationCriteria = new List<EvaluationCriteria>();

            foreach (var criteria in viewModel.CriteriaList)
            {
                float totalScore = 0;
                int count = 0;

                foreach (var subCriteria in criteria.SubCriteriaList)
                {
                    // Extracting selected score for each sub-criteria
                    var score = Request.Form[$"Score_{subCriteria.SubCriteriaId}"];
                    if (!string.IsNullOrEmpty(score))
                    {
                        int parsedScore = Convert.ToInt32(score);
                        totalScore += parsedScore;
                        count++;

                        evaluations.Add(new Evaluation
                        {
                            OjtId = viewModel.OjtId.Value,
                            Sub_CriteriaId = subCriteria.SubCriteriaId, // Ensure you set Sub_CriteriaId
                            Score = parsedScore
                        });
                    }
                }

                // Calculate average for the criteria if there are scores
                if (count > 0)
                {
                    float average = totalScore / count; // Calculate average as a float for accuracy
                    evaluationCriteria.Add(new EvaluationCriteria
                    {
                        CriteriaId = criteria.CriteriaId,
                        EvaluationDate = DateTime.Now,
                        Average = average, // Store the calculated average
                        Comment = viewModel.Comment
                    });
                }
            }


            // Save to the database
            _context.Evaluations.AddRange(evaluations);
            _context.EvaluationCriteria.AddRange(evaluationCriteria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }

}

