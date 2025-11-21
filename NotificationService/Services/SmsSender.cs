using NotificationService.Models;

namespace NotificationService.Services
{
    public class SmsSender : INotificationSender
    {
        public NotificationChannel Channel => NotificationChannel.Sms;
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _from;

        public SmsSender(IConfiguration cfg)
        {
            _accountSid = cfg["Twilio:AccountSid"] ?? "";
            _authToken = cfg["Twilio:AuthToken"] ?? "";
            _from = cfg["Twilio:From"] ?? "";
            // You can initialize TwilioClient here if you add Twilio SDK.
        }

        public async Task SendAsync(Notification notification, CancellationToken ct = default)
        {
            // Example: use Twilio SDK to send a message.
            // Twilio code omitted. Throw NotImplementedException for now
            await Task.CompletedTask;
            // throw new NotImplementedException("Add Twilio SDK and implementation.");
        }
    }
}
