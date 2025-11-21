using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using NotificationService.Models;

namespace NotificationService.Services
{
    public class SmtpSettings { public string Host { get; set; } = null!; public int Port { get; set; } = 587; public string User { get; set; } = null!; public string Pass { get; set; } = null!; public bool UseSsl { get; set; } = true; public string From { get; set; } = null!; }

    public class EmailSender : INotificationSender
    {
        private readonly SmtpSettings _settings;
        public NotificationChannel Channel => NotificationChannel.Email;

        public EmailSender(IOptions<SmtpSettings> opts) => _settings = opts.Value;

        public async Task SendAsync(Notification notification, CancellationToken ct = default)
        {
            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = _settings.UseSsl,
                Credentials = new NetworkCredential(_settings.User, _settings.Pass)
            };

            var mail = new MailMessage(_settings.From, notification.Recipient, notification.Subject, notification.Body);
            await client.SendMailAsync(mail, ct);
        }
    }
}
