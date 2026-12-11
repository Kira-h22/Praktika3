
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;
using NotifyWebApp.Models;
using MailKit;

namespace NotifyWebApp.Services
{
    public class EmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendEmailAsync(Notification notification)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                _settings.SenderName,
                _settings.SenderEmail));

            email.To.Add(MailboxAddress.Parse(
                notification.RecipientEmail));

            email.Subject = notification.Subject;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = notification.Message
            };

            // Добавление файлов к письму
            foreach (var file in notification.Attachments ?? new List<IFormFile>())
            {
                if (file.Length > 0)
                {
                    using var memoryStream = new MemoryStream();

                    await file.CopyToAsync(memoryStream);

                    var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                        ? "application/octet-stream"
                        : file.ContentType;

                    bodyBuilder.Attachments.Add(
                        file.FileName,
                        memoryStream.ToArray(),
                        ContentType.Parse(contentType));
                }
            }

            email.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            var security = _settings.EnableSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.None;

            await smtp.ConnectAsync(
                _settings.SmtpServer,
                _settings.SmtpPort,
                security);

            await smtp.AuthenticateAsync(
                _settings.Username,
                _settings.Password);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
    }
}
