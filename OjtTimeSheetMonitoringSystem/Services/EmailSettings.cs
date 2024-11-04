
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp;
using MimeKit;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using SmtpClient = System.Net.Mail.SmtpClient;
using SmtpStatusCode = System.Net.Mail.SmtpStatusCode;
namespace OjtTimeSheetMonitoringSystem.Services
{
    
    public interface IEmailSender
        {
            Task SendEmailAsync(string email, string subject, string message);
        }
        public class EmailService : IEmailSender
        {
            private readonly string _smtpServer;
            private readonly int _smtpPort;
            private readonly string _smtpUser;
            private readonly string _smtpPassword;
            private readonly bool _enableSsl;


            public EmailService(string smtpServer, int smtpPort, string smtpUser, string smtpPassword, bool enableSsl)
            {
                _smtpServer = smtpServer;
                _smtpPort = smtpPort;
                _smtpUser = smtpUser;
                _smtpPassword = smtpPassword;
                _enableSsl = enableSsl;
            }

            public async Task SendEmailAsync(string email, string subject, string message)
            {
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpUser), // _smtpUser should be your Gmail address
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true // Set to true if the message body contains HTML
                };
                mailMessage.To.Add(new MailAddress(email));

                using (var smtpClient = new SmtpClient(_smtpServer, _smtpPort))
                {
                    smtpClient.Credentials = new NetworkCredential(_smtpUser, _smtpPassword); // Use the App Password here
                    smtpClient.EnableSsl = true; // SSL must be enabled for Gmail

                    try
                    {
                        await smtpClient.SendMailAsync(mailMessage);
                    }
                    catch (SmtpException ex)
                    {
                        Console.WriteLine($"SMTP Exception: {ex.StatusCode} - {ex.Message}");
                        Console.WriteLine($"StackTrace: {ex.StackTrace}");
                        Console.WriteLine($"InnerException: {ex.InnerException?.Message}");
                        throw; // Re-throw for further handling
                    }
                }
            }


        }
    
}
