namespace ForexApi.Models
{
    public class ExchangeRate
    {
        public string Id { get; set; } = string.Empty; 
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal Bid { get; set; }
        public decimal Ask { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
