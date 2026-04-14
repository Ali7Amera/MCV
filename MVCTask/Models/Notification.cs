namespace MVCTask.Models
{
    public enum NotificationType
    {
        Success,
        Error,
        Warning,
        Info
    }

    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Icon => Type switch
        {
            NotificationType.Success => "✅",
            NotificationType.Error   => "❌",
            NotificationType.Warning => "⚠️",
            NotificationType.Info    => "ℹ️",
            _                        => "🔔"
        };
    }
}
