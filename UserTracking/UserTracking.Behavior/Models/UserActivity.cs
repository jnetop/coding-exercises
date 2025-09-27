using UserTracking.Behavior.Enums;

namespace UserTracking.Behavior.Models
{
    public class UserActivity
    {
        public DateTime CreatedAtDt { get; set; }
        public string Username { get; set; }
        public EventType EventType { get; set; }
    }
}
