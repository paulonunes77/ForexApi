using ForexApi.Interfaces;
using ForexApi.Models;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace ForexApi.Services
{
    public class MessageQueueService : IMessageQueueService
    {
        private readonly IConfiguration _configuration;

        public MessageQueueService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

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
        public Task PublishRateCreated(ExchangeRate rate) => Task.CompletedTask;
    }
}
