using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SmartStamp.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmail(
            string toEmail,
            string subject,
            string body)
        {
            var fromEmail =
                _configuration["EmailSettings:FromEmail"];

            var appPassword =
                _configuration["EmailSettings:Password"];

            var smtpHost =
                _configuration["EmailSettings:SmtpHost"];

            var port =
                Convert.ToInt32(
                    _configuration["EmailSettings:Port"]);

            var smtp = new SmtpClient(smtpHost, port)
            {
                Credentials = new NetworkCredential(
                    fromEmail,
                    appPassword),

                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };

            var mail = new MailMessage
            {
                From = new MailAddress(
                    fromEmail!,
                    "SmartStamp"),

                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);

            try
            {
                await smtp.SendMailAsync(mail);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Email sending failed for {Email}",
                    toEmail);

                throw;
            }
        }
    }
}