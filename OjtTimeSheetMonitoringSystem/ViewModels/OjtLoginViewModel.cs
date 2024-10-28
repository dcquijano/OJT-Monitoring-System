using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class OjtLoginViewModel
    {
        
        [Required]
        [Display(Name = "Ojt Id")]
        public int? OjtId { get; set; }
    }
}
