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

        // GET: Evaluations/Create
        public IActionResult Create()
        {
            // Retrieve the OJT list, Criteria list, and Sub-Criteria list
            var ojts = _context.Ojt?.ToList() ?? new List<Ojt>(); // Fallback to empty list if null
            var criteria = _context.Criteria?.ToList() ?? new List<Criteria>();
            var subCriteria = _context.Sub_Criteria?.ToList() ?? new List<Sub_Criteria>();

            // Check if there is any OJT or Criteria available, throw meaningful error if not
            if (!ojts.Any())
            {
                throw new Exception("No OJT entries found or OJT table not initialized.");
            }

            if (!criteria.Any())
            {
                throw new Exception("No Criteria entries found or Criteria table not initialized.");
            }

            // Prepare the ViewModel with SelectList for OJT, Criteria, and Sub-Criteria
            var viewModel = new EvaluationCriteriaViewModel
            {
                OjtList = ojts.Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToList(),

                CriteriaList = criteria.Select(c => new SelectListItem
                {
                    Value = c.CriteriaId.ToString(),
                    Text = c.CriteriaName
                }).ToList(),

                SubCriteriaList = subCriteria.Select(sc => new SelectListItem
                {
                    Value = sc.Sub_CriteriaId.ToString(),
                    Text = sc.Description
                }).ToList()
            };

            // Return the view with the populated ViewModel
            return View(viewModel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvaluationCriteriaViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate available OJTs, Criteria, and Sub-Criteria in case of form validation failure
                viewModel.OjtList = _context.Ojt.Select(o => new SelectListItem
                {
                    Value = o.OjtId.ToString(),
                    Text = o.FullName
                }).ToList();

                viewModel.CriteriaList = _context.Criteria.Select(c => new SelectListItem
                {
                    Value = c.CriteriaId.ToString(),
                    Text = c.CriteriaName
                }).ToList();

                viewModel.SubCriteriaList = _context.Sub_Criteria.Select(sc => new SelectListItem
                {
                    Value = sc.Sub_CriteriaId.ToString(),
                    Text = sc.Description
                }).ToList();

                return View(viewModel);
            }

            var evaluation = new Evaluation
            {
                OjtId = viewModel.OjtId,
                Score = viewModel.Score,
            };

            var evaluationCriteria = new EvaluationCriteria
            {
                CriteriaId = viewModel.CriteriaId,
                EvaluationCriteriaId = viewModel.EvaluationCriteriaId,
                EvaluationDate = DateTime.Now,
                Average = 0, // default for average 
                Comment = viewModel.Comment
            };

            if (viewModel.Sub_CriteriaId.HasValue)
            {
                var subCriteria = new Sub_Criteria
                {
                    Sub_CriteriaId = viewModel.Sub_CriteriaId.Value,
                };

                _context.Sub_Criteria.Add(subCriteria);
            }

            _context.Evaluations.Add(evaluation);
            _context.EvaluationCriteria.Add(evaluationCriteria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }

}

