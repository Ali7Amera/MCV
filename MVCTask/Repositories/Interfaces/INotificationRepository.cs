using MVCTask.Models;

namespace MVCTask.Repositories.Interfaces
{
    /// <summary>
    /// ✅ ISP - Interface خاص بـ Notifications
    /// </summary>
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetUnreadAsync();
        Task MarkAllAsReadAsync();
        Task MarkAsReadAsync(int id);
        Task<int> GetUnreadCountAsync();
    }
}
