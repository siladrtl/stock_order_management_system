using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace projeApi.Services
{
    public class SmtpEmailSenderService : IEmailSenderService
    {
        private readonly SmtpOptions _opt;
        private readonly bool _dryRun;

        public SmtpEmailSenderService(IOptions<SmtpOptions> opt)
        {
            _opt = opt.Value;
            _dryRun = string.IsNullOrWhiteSpace(_opt.User) || string.IsNullOrWhiteSpace(_opt.Pass);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            if (_dryRun)
            {
                Console.WriteLine($"[DRY-RUN EMAIL] To={toEmail} Subject={subject} Body={htmlBody}");
                await Task.CompletedTask;
                return;
            }

            using var client = new SmtpClient(_opt.Host, _opt.Port)
            {
                EnableSsl = _opt.EnableSsl,
                Credentials = new NetworkCredential(_opt.User, _opt.Pass)
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_opt.User, "Şifre Sıfırlama"),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            mail.To.Add(toEmail);

            await client.SendMailAsync(mail);
        }
    }
}

    