using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static OjtTimeSheetMonitoringSystem.Program;

namespace OjtTimeSheetMonitoringSystem.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
        Task TestSmtpConnection();
    }

    public class EmailHelper : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailHelper> _logger;

        public EmailHelper(IConfiguration configuration, ILogger<EmailHelper> logger)
        {
            _emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>();
            _logger = logger;

            ValidateConfiguration();
        }

        private void ValidateConfiguration()
        {
            if (string.IsNullOrEmpty(_emailSettings?.SmtpPassword))
                throw new System.InvalidOperationException("SMTP password not configured");
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            using var smtpClient = CreateSmtpClient();
            using var mailMessage = CreateMailMessage(toEmail, subject, message);

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation($"Email sent to {toEmail}");
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, $"SMTP Error {ex.StatusCode}: {ex.Message}");
                throw new EmailDeliveryException("Email delivery failed", ex);
            }
        }

        private SmtpClient CreateSmtpClient() => new SmtpClient(_emailSettings.SmtpServer)
        {
            Port = _emailSettings.SmtpPort,
            Credentials = new NetworkCredential(
                _emailSettings.SmtpUser,
                _emailSettings.SmtpPassword
            ),
            EnableSsl = _emailSettings.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Timeout = 15000 // 15-second timeout
        };

        private MailMessage CreateMailMessage(string toEmail, string subject, string message) => new MailMessage
        {
            From = new MailAddress(_emailSettings.SmtpUser, _emailSettings.DisplayName),
            Subject = subject,
            Body = message,
            IsBodyHtml = true,
            Headers = {
                ["X-Mailer"] = "OJTS-Monitoring-System",
                ["Priority"] = "1" // High priority
            }
        };

        public async Task TestSmtpConnection()
        {
            using var client = CreateSmtpClient();
            try
            {
                await client.SendMailAsync(
                    new MailMessage(_emailSettings.SmtpUser, _emailSettings.SmtpUser)
                    {
                        Subject = "SMTP Connection Test",
                        Body = "This is a test message from the monitoring system"
                    }
                );
                _logger.LogInformation("SMTP connection test successful");
            }
            catch (SmtpException ex)
            {
                _logger.LogCritical(ex, "SMTP connection test failed");
                throw;
            }
        }
    }
}