using Confluent.Kafka;
using System.Text.Json;
using TransactionsService.Models;

namespace TransactionsService.Messaging
{
    public interface IKafkaProducer
    {
        Task PublishAsync(string topic, TransactionCreatedEvent evt, CancellationToken ct);
    }

    public class KafkaProducer(IProducer<string, string> producer) : IKafkaProducer
    {
        public async Task PublishAsync(string topic, TransactionCreatedEvent evt, CancellationToken ct)
        {
            var payload = JsonSerializer.Serialize(evt);
            await producer.ProduceAsync(topic, new Message<string, string> { Key = evt.Date.ToString(), Value = payload }, ct);
        }
    }

    public static class KafkaExtensions
    {
        public static void AddKafkaProducer(this IServiceCollection services, IConfiguration config)
        {
            var bootstrap = config["Kafka:BootstrapServers"] ?? "localhost:9092";
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = bootstrap,
                EnableIdempotence = true,
                Acks = Acks.All
            };
            services.AddSingleton<IProducer<string, string>>(_ => new ProducerBuilder<string, string>(producerConfig).Build());
            services.AddSingleton<IKafkaProducer, KafkaProducer>();
        }
    }
}
