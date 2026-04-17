using ForexApi.Models;

namespace ForexApi.Interfaces
{
    public interface IMessageQueueService
    {
        Task PublishRateCreated(ExchangeRate rate);
    }
}
