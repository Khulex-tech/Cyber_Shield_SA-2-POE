namespace Cyber_Shield_SA.Models
{
    public class CyberTask
    {
        public int CyberTaskId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime? ReminderDateTime { get; set; }
        public int? ReminderMinutes { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
