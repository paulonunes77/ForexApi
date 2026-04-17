using ForexApi.Interfaces;
using ForexApi.Models;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace ForexApi.Services
{
    /// <summary>
    /// Implementation of IMessageQueueService using RabbitMQ.Client (v7+).
    /// Manages asynchronous connection and message publishing to the broker.
    /// </summary>
    public class MessageQueueService : IMessageQueueService
    {
        private readonly IConfiguration _configuration;

        public MessageQueueService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        /// <summary>
        /// Publishes an event when a new exchange rate is created.
        /// </summary>
        /// <param name="rate">The exchange rate data to publish.</param>
        public async Task PublishRateCreated(ExchangeRate rate)
        {            
            var factory = new ConnectionFactory { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "forex_rates_updated",
                                    durable: false,
                                    exclusive: false,
                                    autoDelete: false,
                                    arguments: null);

            var message = JsonSerializer.Serialize(rate);
            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(exchange: string.Empty,
                                            routingKey: "forex_rates_updated",
                                            body: body);
        }
    }
    public class MockMessageQueueService : IMessageQueueService
    {
        /// <summary>
        /// Connects to RabbitMQ and publishes a JSON-serialized ExchangeRate to the 'forex_rates_updated' queue.
        /// </summary>
        public Task PublishRateCreated(ExchangeRate rate) => Task.CompletedTask;
    }
}
