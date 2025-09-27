using UserTracking.Behavior.Services.Interfaces;

namespace UserTracking.Api
{
    public class BackgroundConsumerService(IServiceScopeFactory _serviceScopeFactory) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceScopeFactory.CreateScope();

            var _service = scope.ServiceProvider.GetRequiredService<IUserActivityService>();

            await _service.Setup();

            await _service.Consume(cancellationToken);
        }
    }
}
