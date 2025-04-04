using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class PushSubscription
    {
        [Key]
        public int PushSubscriptionId { get; set; }
        public string Endpoint { get; set; }
        public string P256dh { get; set; }
        public string Auth { get; set; }
        public int OjtId { get; set; }  // Link to OJT user

    }
}
