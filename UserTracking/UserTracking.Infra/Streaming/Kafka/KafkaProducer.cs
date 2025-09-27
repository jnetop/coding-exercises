using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using UserTracking.Behavior.Abstractions.Streaming;
using UserTracking.Behavior.Models;
using UserTracking.Infra.Streaming.Kafka.Configuration;

namespace UserTracking.Infra.Streaming.Kafka
{
    public class KafkaProducer(ILogger<KafkaProducer> _logger, KafkaConfiguration _config) : IStreamProducer
    {
        public void Publish(UserActivity userActivity)
        {
            ProducerConfig producerConfig = new ProducerConfig
            {
                BootstrapServers = _config.Server,
                SaslUsername = _config.SaslUsername,
                SaslPassword = _config.SaslPassword,
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain
            };

            try
            {
                using var producer = new ProducerBuilder<Null, string>(producerConfig).Build();
                
                string userActivitySerialized = JsonSerializer.Serialize(userActivity);

                producer.Produce(_config.TopicName, new Message<Null, string> { Value = userActivitySerialized }, (deliveryReport) =>
                {
                    if (deliveryReport.Error.IsError)
                        _logger.LogError("Error producing message: {reason}", deliveryReport.Error.Reason);
                    else
                        _logger.LogInformation("Produced message to: {offset}", deliveryReport.TopicPartitionOffset);
                });
                
                producer.Flush();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error trying to produce a message.");
            }
        }
    }
}
