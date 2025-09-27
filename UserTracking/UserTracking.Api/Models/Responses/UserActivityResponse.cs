using UserTracking.Behavior.Enums;

namespace UserTracking.Api.Models.Responses
{
    public class UserActivityResponse
    {
        public DateTime CreatedAtDt { get; set; }
        public string Username { get; set; }
        public string EventType { get; set; }
    }
}
