using ForexApi.Models;

namespace ForexApi.Interfaces
{
    /// <summary>
    /// Defines the contract for publishing events to a message broker.
    /// </summary>
    public interface IMessageQueueService
    {
        /// <summary>
        /// Publishes an event when a new exchange rate is created.
        /// </summary>
        /// <param name="rate">The exchange rate data to publish.</param>
        Task PublishRateCreated(ExchangeRate rate);
    }
}
