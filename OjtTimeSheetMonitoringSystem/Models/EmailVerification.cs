namespace OjtTimeSheetMonitoringSystem.Models
{
    public class EmailVerification
    {
        public int Id { get; set; }  // Primary Key
        public string VerificationCode { get; set; }  // The verification code
        public int? AdminId { get; set; }  // Nullable Foreign key reference to the Admin
        public int? OjtId { get; set; }  // Nullable Foreign key reference to the Ojt
        public DateTime DateGenerated { get; set; }  // The date and time the code was generated
        public string Email { get; set; }  // Store the email here

        // Navigation properties to Admin and Ojt
        public virtual Admin Admin { get; set; }
        public virtual Ojt Ojt { get; set; }
    }
}
