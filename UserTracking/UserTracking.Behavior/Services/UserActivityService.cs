using UserTracking.Behavior.Abstractions.Repositories;
using UserTracking.Behavior.Abstractions.Streaming;
using UserTracking.Behavior.Models;
using UserTracking.Behavior.Services.Interfaces;

namespace UserTracking.Behavior.Services
{
    public class UserActivityService(IStreamCreator _creator,
                                     IStreamProducer _producer,
                                     IStreamConsumer _consumer,
                                     IRepository<UserActivity> _repository) : IUserActivityService
    {
        public async Task Setup() 
            => await _creator.Create();

        public async Task Consume(CancellationToken cancellationToken)
            => await _consumer.Consume(cancellationToken);

        public void Produce(UserActivity userActivity)
            => _producer.Publish(userActivity);

        public IEnumerable<UserActivity> List()
            => _repository.List();
    }
}
