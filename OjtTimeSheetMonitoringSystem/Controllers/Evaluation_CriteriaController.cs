using Microsoft.AspNetCore.Mvc;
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
                    SubCriteriaDescription = e.Sub_Criteria.Description,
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
                    Comments = e.EvaluationCriterias
                        .Select(ec => ec.Comments)
                        .FirstOrDefault(),
                })
                .ToList();

            return View(evaluations);
        }

    }
}
