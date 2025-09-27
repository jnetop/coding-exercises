using UserTracking.Behavior.Models;

namespace UserTracking.Behavior.Services.Interfaces
{
    public interface IUserActivityService
    {
        Task Setup();
        Task Consume(CancellationToken cancellationToken);
        void Produce(UserActivity userActivity);
        IEnumerable<UserActivity> List();
    }
}
