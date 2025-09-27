using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using UserTracking.Behavior.Abstractions.Repositories;
using UserTracking.Behavior.Abstractions.Streaming;
using UserTracking.Behavior.Models;
using UserTracking.Infra.Streaming.Kafka.Configuration;

namespace UserTracking.Infra.Streaming.Kafka
{
    public class KafkaConsumer(ILogger<KafkaConsumer> _logger,
                               KafkaConfiguration _config,
                               IRepository<UserActivity> _repository) : IStreamConsumer
    {
        public async Task Consume(CancellationToken cancellationToken)
        {
            await Task.Run(() =>
            {
                ConsumerConfig consumerConfig = new ConsumerConfig
                {
                    BootstrapServers = _config.Server,
                    SaslUsername = _config.SaslUsername,
                    SaslPassword = _config.SaslPassword,
                    SecurityProtocol = SecurityProtocol.SaslSsl,
                    SaslMechanism = SaslMechanism.Plain,
                    GroupId = _config.GroupId,
                    AutoOffsetReset = AutoOffsetReset.Earliest
                };

                using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

                try
                {
                    consumer.Subscribe(_config.TopicName);

                    while (!cancellationToken.IsCancellationRequested)
                    {
                        try
                        {
                            var message = consumer.Consume(cancellationToken);

                            if (message?.Message?.Value != null)
                            {
                                UserActivity userActivity = JsonSerializer.Deserialize<UserActivity>(message.Value);

                                _repository.Add(userActivity);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error trying to consume a message.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error trying to subscribe at the topic.");
                    consumer.Close();
                    throw;
                }
            }, cancellationToken);
        }
    }
}
