namespace UserTracking.Behavior.Abstractions.Streaming
{
    public interface IStreamConsumer
    {
        Task Consume(CancellationToken cancellationToken);
    }
}
