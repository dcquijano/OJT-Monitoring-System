namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class CriteriaCreateViewModel
    {
        public int? CriteriaId { get; set; }
        public string? CriteriaName { get; set; }
        public List<string> Descriptions { get; set; } = new List<string>();
    }
}
