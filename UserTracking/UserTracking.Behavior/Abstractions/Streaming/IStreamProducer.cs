using UserTracking.Behavior.Models;

namespace UserTracking.Behavior.Abstractions.Streaming
{
    public interface IStreamProducer
    {
        void Publish(UserActivity userActivity);
    }
}
