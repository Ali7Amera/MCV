using Microsoft.AspNetCore.Mvc;
using MVCTask.Repositories.Interfaces;

namespace MVCTask.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationRepository _notifRepo;

        public NotificationController(INotificationRepository notifRepo)
        {
            _notifRepo = notifRepo;
        }

        // AJAX: GET unread count
        public async Task<IActionResult> GetUnreadCount()
        {
            var count = await _notifRepo.GetUnreadCountAsync();
            return Json(new { count });
        }

        // AJAX: GET all notifications (for dropdown)
        public async Task<IActionResult> GetAll()
        {
            var notifications = await _notifRepo.GetAllAsync();
            return Json(notifications);
        }

        // POST: Mark single as read
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notifRepo.MarkAsReadAsync(id);
            return Json(new { success = true });
        }

        // POST: Mark all as read
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            await _notifRepo.MarkAllAsReadAsync();
            return Json(new { success = true });
        }
    }
}
