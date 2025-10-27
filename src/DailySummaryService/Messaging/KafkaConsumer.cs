using Confluent.Kafka;
using System.Text.Json;
using DailySummaryService.Models;
using DailySummaryService.Data;
using Microsoft.EntityFrameworkCore;

namespace DailySummaryService.Messaging
{
    public class KafkaWorker(
        ILogger<KafkaWorker> logger,
        IServiceProvider sp,
        IConfiguration config) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var topic = config["Kafka:Topics:Transactions"] ?? "transactions.created";
            var conf = new ConsumerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092",
                GroupId = config["Kafka:GroupId"] ?? "daily-summary-consumer",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };

            using var consumer = new ConsumerBuilder<string, string>(conf).Build();
            consumer.Subscribe(topic);
            logger.LogInformation("Kafka consumer subscribed to {Topic}", topic);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var cr = consumer.Consume(stoppingToken);
                    var evt = JsonSerializer.Deserialize<TransactionCreatedEvent>(cr.Message.Value);
                    if (evt is null) continue;

                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    // Upsert summary for the date
                    var existing = await db.Summaries.FirstOrDefaultAsync(x => x.Date == evt.Date, stoppingToken);
                    if (existing is null)
                    {
                        existing = new DailySummary { Date = evt.Date, Total = evt.Amount, TransactionsCount = 1 };
                        db.Summaries.Add(existing);
                    }
                    else
                    {
                        existing.Total += evt.Amount;
                        existing.TransactionsCount += 1;
                        existing.UpdatedAt = DateTime.UtcNow;
                    }
                    await db.SaveChangesAsync(stoppingToken);
                    logger.LogInformation("Summary updated for {Date}. Total={Total}", evt.Date, existing.Total);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                logger.LogError(ex, "Kafka consumer error");
            }
            finally
            {
                consumer.Close();
            }
        }
    }

    public static class KafkaExtensions
    {
        public static void AddKafkaConsumer(this IServiceCollection services, IConfiguration config)
        {
            services.AddHostedService<KafkaWorker>();
        }
    }
}
