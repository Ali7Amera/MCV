using MVCTask.Models;
using MVCTask.Repositories.Interfaces;

namespace MVCTask.Repositories.Implementations
{
    /// <summary>
    /// ✅ SRP - مسؤوليته فقط: إدارة Notifications
    /// ✅ LSP - يطبق INotificationRepository بالكامل
    /// </summary>
    public class NotificationRepository : INotificationRepository
    {
        private static readonly List<Notification> _notifications = new()
        {
            new Notification { Id=1, Title="Welcome!",        Message="Welcome to the system.",          Type=NotificationType.Info,    IsRead=false, CreatedAt=DateTime.UtcNow.AddHours(-1) },
            new Notification { Id=2, Title="Low Stock Alert", Message="USB-C Hub has only 5 items left.",Type=NotificationType.Warning, IsRead=false, CreatedAt=DateTime.UtcNow.AddMinutes(-30) },
            new Notification { Id=3, Title="Order Complete",  Message="Order #1042 was fulfilled.",      Type=NotificationType.Success, IsRead=false, CreatedAt=DateTime.UtcNow.AddMinutes(-10) },
            new Notification { Id=4, Title="Payment Failed",  Message="Order #1043 payment failed.",     Type=NotificationType.Error,   IsRead=true,  CreatedAt=DateTime.UtcNow.AddDays(-1) },
        };
        private static int _nextId = 5;

        public Task<IEnumerable<Notification>> GetAllAsync()
            => Task.FromResult<IEnumerable<Notification>>(_notifications.OrderByDescending(n => n.CreatedAt));

        public Task<Notification?> GetByIdAsync(int id)
            => Task.FromResult(_notifications.FirstOrDefault(n => n.Id == id));

        public Task AddAsync(Notification entity)
        {
            entity.Id = _nextId++;
            entity.CreatedAt = DateTime.UtcNow;
            _notifications.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Notification entity)
        {
            var idx = _notifications.FindIndex(n => n.Id == entity.Id);
            if (idx >= 0) _notifications[idx] = entity;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var notif = _notifications.FirstOrDefault(n => n.Id == id);
            if (notif != null) _notifications.Remove(notif);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(int id)
            => Task.FromResult(_notifications.Any(n => n.Id == id));

        public Task<IEnumerable<Notification>> GetUnreadAsync()
            => Task.FromResult<IEnumerable<Notification>>(
                _notifications.Where(n => !n.IsRead).OrderByDescending(n => n.CreatedAt));

        public Task<int> GetUnreadCountAsync()
            => Task.FromResult(_notifications.Count(n => !n.IsRead));

        public Task MarkAsReadAsync(int id)
        {
            var notif = _notifications.FirstOrDefault(n => n.Id == id);
            if (notif != null) notif.IsRead = true;
            return Task.CompletedTask;
        }

        public Task MarkAllAsReadAsync()
        {
            _notifications.ForEach(n => n.IsRead = true);
            return Task.CompletedTask;
        }
    }
}
