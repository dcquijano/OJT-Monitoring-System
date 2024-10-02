using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class EvaluationCriteriaController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public EvaluationCriteriaController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var evaluations = (from e in _context.Evaluation // Ensure this matches your DbSet name
                               join o in _context.Ojt on e.OjtId equals o.OjtId // Ensure the correct name is used
                               join c in _context.Criteria on e.CriteriaId equals c.CriteriaId
                               join sc in _context.Sub_Criteria on c.CriteriaId equals sc.CriteriaId // Joining on the correct relationship
                               join ec in _context.Evaluation_Criteria on e.EvaluationId equals ec.EvaluationId // Join with Evaluation_Criteria
                               select new EvaluationViewModel
                               {
                                   EvaluationId = e.EvaluationId,
                                   EvaluationDate = e.EvaluationDate,
                                   OjtId = e.OjtId,
                                   CriteriaId = e.CriteriaId,
                                   CriteriaName = c.CriteriaName,
                                   Sub_CriteriaId = sc.Sub_CriteriaId,
                                   SubCriteriaDescription = sc.Description,
                                   Score = e.Score,
                                   Average = ec.Average, // Fetching the average from Evaluation_Criteria
                                   Comments = ec.Comments // Fetching comments from Evaluation_Criteria
                               }).ToList();

            return View(evaluations);
        }


        // GET: Evaluation/Create
        public IActionResult Create()
        {
            // Prepare any data needed for the view, such as Ojt and Criteria lists
            ViewBag.Ojts = _context.Ojt.ToList(); // Assuming you have a DbSet for Ojt
            ViewBag.Criteria = _context.Criteria.ToList(); // Assuming you have a DbSet for Criteria
            ViewBag.SubCriteria = _context.Sub_Criteria.ToList(); // Assuming you have a DbSet for Sub_Criteria

            // Pass an empty EvaluationViewModel to the view
            return View(new EvaluationViewModel());
        }
        // POST: Evaluation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvaluationViewModel evaluationViewModel)
        {
            if (ModelState.IsValid)
            {
                // Create an Evaluation instance based on the ViewModel
                var evaluation = new Evaluation
                {
                    EvaluationDate = evaluationViewModel.EvaluationDate,
                    OjtId = evaluationViewModel.OjtId,
                    CriteriaId = evaluationViewModel.CriteriaId,
                    Score = evaluationViewModel.Score,
                    // Average is not set here, as it's handled separately
                    Evaluation_Criterias = new List<Evaluation_Criteria>() // Initialize if needed
                };

                // Add the evaluation to the context and save
                _context.Evaluation.Add(evaluation);
                await _context.SaveChangesAsync();

                // Calculate the average if needed after saving
                var evaluations = await _context.Evaluation
                    .Where(e => e.OjtId == evaluation.OjtId) // Adjust condition as necessary
                    .ToListAsync();

                // Example: Calculate the average score for this OJT
                if (evaluations.Any())
                {
                    var averageScore = evaluations.Average(e => e.Score ?? 0);
                    // Update the evaluation with the calculated average if necessary
                    // This could be stored separately or handled differently based on your logic
                }

                return RedirectToAction(nameof(Index)); // Redirect to the index action after saving
            }

            // If we get here, something went wrong, so we need to repopulate the dropdowns
            ViewBag.Ojts = await _context.Ojt.ToListAsync();
            ViewBag.Criteria = await _context.Criteria.ToListAsync();
            ViewBag.SubCriteria = await _context.Sub_Criteria.ToListAsync();
            return View(evaluationViewModel);
        }



    }

}

