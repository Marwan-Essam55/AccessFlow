using AccessFlowAPI.Hubs;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace AccessFlowAPI.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task NotifyUserAsync(int userId, string type, string message, object? data = null)
        {
            var payload = new
            {
                Type = type,
                Message = message,
                Data = data,
                TimestampUtc = DateTime.UtcNow
            };

            return _hubContext.Clients
                .User(userId.ToString())
                .SendAsync("ReceiveNotification", payload);
        }

        public Task NotifyItGroupAsync(string type, string message, object? data = null)
        {
            var payload = new
            {
                Type = type,
                Message = message,
                Data = data,
                TimestampUtc = DateTime.UtcNow
            };

            return _hubContext.Clients
                .Group("IT")
                .SendAsync("ReceiveNotification", payload);
        }
    }
}