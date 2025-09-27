using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.Extensions.Logging;
using UserTracking.Behavior.Abstractions.Streaming;
using UserTracking.Infra.Streaming.Kafka.Configuration;

namespace UserTracking.Infra.Streaming.Kafka
{
    public class KafkaTopicCreator(ILogger<KafkaTopicCreator> _logger, KafkaConfiguration _config) : IStreamCreator
    {
        public async Task Create()
        {
            AdminClientConfig adminClientConfig = new AdminClientConfig
            {
                BootstrapServers = _config.Server,
                SaslUsername = _config.SaslUsername,
                SaslPassword = _config.SaslPassword,
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain
            };

            using var client = new AdminClientBuilder(adminClientConfig).Build();

            try
            {
                if (!TopicExists(client, _config.TopicName))
                {
                    var topicSpecification = new TopicSpecification
                    {
                        Name = _config.TopicName,
                        NumPartitions = 1,
                        ReplicationFactor = 3
                    };

                    await client.CreateTopicsAsync([topicSpecification]);

                    _logger.LogInformation("The topic was created.");
                }
                else
                {
                    _logger.LogInformation("The topic was found.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error trying to create the topic.");
                throw;
            }
        }

        private bool TopicExists(IAdminClient client, string topicName)
        {
            try
            {
                var metadata = client.GetMetadata(TimeSpan.FromSeconds(10));
                return metadata.Topics.Any(t => t.Topic.Equals(_config.TopicName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error trying to verify if the topic exists.");
                throw;
            }
        }
    }
}
