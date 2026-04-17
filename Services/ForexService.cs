using ForexApi.Data;
using ForexApi.Interfaces;
using ForexApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ForexApi.Services
{
    /// <summary>
    /// Handles business logic for foreign exchange operations, 
    /// including database persistence and external API integration.
    /// </summary>
    public class ForexService
    {
        private readonly AppDbContext _db;
        private readonly HttpClient _http;
        private const string ApiKey = "VO2BEFK2UUBWRY7Z";
        private readonly IMessageQueueService _mqService;

        public ForexService(AppDbContext db, HttpClient http, IMessageQueueService mqService)
        {
            _db = db;
            _http = http;
            _mqService = mqService;
        }
        
        /// <summary>
        /// Retrieves the exchange rate for a specific currency pair.
        /// </summary>
        /// <param name="from">The base currency code.</param>
        /// <param name="to">The target currency code.</param>
        /// <returns>The exchange rate if found; otherwise, null.</returns>
        public async Task<ExchangeRate?> GetRateAsync(string from, string to)
        {
            var id = $"{from}-{to}".ToUpper();

            // 1. Verificar base de dados
            var rate = await _db.Rates.FirstOrDefaultAsync(r => r.Id == id);
            if (rate != null) return rate;

            // 2. Se não existir, procurar na AlphaVantage            
            var url = $"https://alphavantage.co/query?function=CURRENCY_EXCHANGE_RATE&from_currency={from}&to_currency={to}&apikey={ApiKey}";
        
            var response = await _http.GetFromJsonAsync<AlphaVantageResponse>(url);

            if (response?.RealTimeRate == null) return null;

            var newRate = new ExchangeRate
            {
                Id = id,
                FromCurrency = from.ToUpper(),
                ToCurrency = to.ToUpper(),
                Bid = decimal.Parse(response.RealTimeRate.BidPrice),
                Ask = decimal.Parse(response.RealTimeRate.AskPrice),
                LastUpdated = DateTime.UtcNow
            };

            // 3. Guardar no DB
            _db.Rates.Add(newRate);
            await _db.SaveChangesAsync();
            await _mqService.PublishRateCreated(newRate);

            return newRate;
        }
        
        /// <summary>
        /// Updates an existing currency pair rate in the database.
        /// </summary>
        /// <param name="id">The pair identifier (e.g., USD-EUR)</param>
        /// <param name="bid">The new bid price</param>
        /// <param name="ask">The new ask price</param>
        /// <returns>True if the update was successful; otherwise, false.</returns>
        public async Task<bool> UpdateRateAsync(string id, decimal bid, decimal ask)
        {
            var rate = await _db.Rates.FindAsync(id.ToUpper());
            if (rate == null) return false;

            rate.Bid = bid;
            rate.Ask = ask;
            rate.LastUpdated = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }
        
        /// <summary>
        /// Deletes a currency pair rate from the system.
        /// </summary>
        /// <param name="id">The pair identifier to remove</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        public async Task<bool> DeleteRateAsync(string id)
        {
            var rate = await _db.Rates.FindAsync(id.ToUpper());
            if (rate == null) return false;

            _db.Rates.Remove(rate);
            await _db.SaveChangesAsync();
            return true;
        }

    }

    #region ..::HELPERS::..

    public class AlphaVantageResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("Realtime Currency Exchange Rate")]
        public RealTimeRate? RealTimeRate { get; set; }
    }

    public class RealTimeRate
    {
        [System.Text.Json.Serialization.JsonPropertyName("8. Bid Price")]
        public string BidPrice { get; set; } = "0";
        [System.Text.Json.Serialization.JsonPropertyName("9. Ask Price")]
        public string AskPrice { get; set; } = "0";
    }
    #endregion
}
