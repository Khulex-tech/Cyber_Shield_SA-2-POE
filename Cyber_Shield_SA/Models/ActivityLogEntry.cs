namespace Cyber_Shield_SA.Models
{
    public class ActivityLogEntry
    {
        public int ActivityLogEntryId { get; set; }
        public string Action { get; set; } = "";
        public string Details { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
