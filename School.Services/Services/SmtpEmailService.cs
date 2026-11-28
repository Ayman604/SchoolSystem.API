using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using School.Services.Abstraction;

namespace School.Services.Services;

public sealed class SmtpEmailService(IConfiguration configuration) : IEmailService
{
    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
    {
        var section = configuration.GetSection("Smtp");
        using var client = new SmtpClient(section["Host"], section.GetValue<int>("Port"))
        {
            EnableSsl = section.GetValue("EnableSsl", true),
            Credentials = new NetworkCredential(section["Username"], section["Password"])
        };
        using var message = new MailMessage(section["SenderEmail"]!, recipient, subject, body);
        await client.SendMailAsync(message, cancellationToken);
    }
}
