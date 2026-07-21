using Microsoft.Extensions.Logging;
using SmartStamp.Models;
using SmartStamp.Pages.Data;

namespace SmartStamp.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            AppDbContext context,
            ILogger<NotificationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void AddNotification(
            string username,
            string title,
            string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                    return;

                var notification = new Notification
                {
                    UserEmail = username,
                    Title = title,
                    Message = message,
                    CreatedAt = DateTime.Now
                };

                _context.Notifications.Add(notification);
                _context.SaveChanges();

                _logger.LogInformation(
                    "Notification created for {Email}",
                    username);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to create notification for {Email}",
                    username);
            }
        }
    }
}