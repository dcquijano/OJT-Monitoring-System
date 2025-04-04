using static OjtTimeSheetMonitoringSystem.Program;
using System.Net.Mail;
using System.Net;

public class EmailHelper
{
    private readonly EmailSettings _emailSettings;

    public EmailHelper(IConfiguration configuration)
    {
        _emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>();
    }

    public async Task SendEmailAsync(string toEmail, string subject, string message)
    {
        using var smtpClient = new SmtpClient()
        {
            Host = _emailSettings.SmtpServer,
            Port = _emailSettings.SmtpPort,
            EnableSsl = _emailSettings.EnableSsl,
            UseDefaultCredentials = false, // This is important! Set to false BEFORE setting credentials
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential(_emailSettings.SmtpUser, _emailSettings.SmtpPassword)
        };

        using var mailMessage = new MailMessage
        {
            From = new MailAddress(_emailSettings.SmtpUser),
            Subject = subject,
            Body = message,
            IsBodyHtml = true,
        };

        mailMessage.To.Add(toEmail);
        await smtpClient.SendMailAsync(mailMessage);
        try
        {
            await smtpClient.SendMailAsync(mailMessage);
        }
        catch (SmtpException ex)
        {
            Console.WriteLine($"SMTP Error: {ex.Message}");
            Console.WriteLine($"Status Code: {ex.StatusCode}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
            }
            throw; // Re-throw to maintain the original behavior
        }
    }
}