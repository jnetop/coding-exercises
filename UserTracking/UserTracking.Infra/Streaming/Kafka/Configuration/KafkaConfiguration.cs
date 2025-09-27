namespace UserTracking.Infra.Streaming.Kafka.Configuration
{
    public class KafkaConfiguration
    {
        public string Server {  get; set; }
        public string SaslUsername {  get; set; }
        public string SaslPassword { get; set; }
        public string TopicName { get; set; }
        public string GroupId { get; set; }
    }
}
