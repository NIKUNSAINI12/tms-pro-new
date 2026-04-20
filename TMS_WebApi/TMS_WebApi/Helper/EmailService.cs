using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

public class EmailService
{
    private readonly string smtpServer;
    private readonly int smtpPort;
    private readonly string smtpUser;
    private readonly string smtpPass;

    public EmailService(IConfiguration configuration)
    {
        smtpServer = configuration["EmailSettings:SmtpServer"];
        smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"]);
        smtpUser = configuration["EmailSettings:SmtpUser"];
        smtpPass = configuration["EmailSettings:SmtpPass"];
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            using (var client = new SmtpClient(smtpServer, smtpPort))
            {
                client.Credentials = new NetworkCredential(smtpUser, smtpPass);
                client.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(smtpUser),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
            }
            return true; // Email sent successfully
        }
        catch (Exception ex)
        {
            // Optionally log the exception here
            Console.WriteLine($"Error sending email: {ex.Message}");
            return false; // Email sending failed
        }
    }
}
