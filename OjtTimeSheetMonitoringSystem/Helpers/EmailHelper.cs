using static OjtTimeSheetMonitoringSystem.Program;
using System.Net.Mail;
using System.Net;

public class EmailHelper
{
    private readonly EmailSettings _emailSettings;


    public EmailHelper(IConfiguration configuration)
    {
        // Read the EmailSettings section from the appsettings.json
        _emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>();
    }

    public async Task SendEmailAsync(string toEmail, string subject, string message)
    {
        var smtpClient = new SmtpClient(_emailSettings.SmtpServer)
        {
            Port = _emailSettings.SmtpPort,
            Credentials = new NetworkCredential(_emailSettings.SmtpUser, _emailSettings.SmtpPassword),
            EnableSsl = _emailSettings.EnableSsl
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_emailSettings.SmtpUser),
            Subject = subject,
            Body = message,
            IsBodyHtml = true,
        };

        mailMessage.To.Add(toEmail);
        await smtpClient.SendMailAsync(mailMessage);
    }
}
