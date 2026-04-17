namespace ForexApi.Models
{
    /// <summary>
    /// Represents a foreign exchange rate pair with its pricing and metadata.
    /// </summary>
    public class ExchangeRate
    {
        /// <summary>
        /// Unique identifier for the pair (e.g., "USD-EUR").
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// The source currency code.
        /// </summary>
        public string FromCurrency { get; set; } = string.Empty;

        /// <summary>
        /// The target currency code.
        /// </summary>
        public string ToCurrency { get; set; } = string.Empty;

        /// <summary>
        /// The highest price a buyer is willing to pay.
        /// </summary>
        public decimal Bid { get; set; }

        /// <summary>
        /// The lowest price a seller is willing to accept.
        /// </summary>
        public decimal Ask { get; set; }

        /// <summary>
        /// Timestamp of the last successful update.
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }
}
