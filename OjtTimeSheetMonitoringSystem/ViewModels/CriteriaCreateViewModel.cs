namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class CriteriaCreateViewModel
    {
        public int? CriteriaId { get; set; }
        public string? CriteriaName { get; set; }
        // List of descriptions (mapped to SubCriterias)
        public List<string> Descriptions { get; set; } = new List<string>();
    }
}
