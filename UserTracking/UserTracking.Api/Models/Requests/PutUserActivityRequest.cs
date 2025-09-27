using UserTracking.Behavior.Enums;

namespace UserTracking.Api.Models.Requests
{
    public class PutUserActivityRequest
    {
        public string Username { get; set; }
        public string EventType { get; set; }
    }
}
