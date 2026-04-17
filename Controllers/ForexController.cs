using Microsoft.AspNetCore.Mvc;
using ForexApi.Services;

namespace ForexApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ForexController : ControllerBase
    {

        private readonly ForexService _service;

        public ForexController(ForexService service) => _service = service;

        /// <summary>
        /// Retrieves the exchange rate for a specific currency pair.
        /// </summary>
        /// <remarks>
        /// Checks the database first. If not found, fetches from AlphaVantage API, 
        /// stores it, and triggers an asynchronous event.
        /// </remarks>
        /// <param name="from">Base currency code (e.g., USD)</param>
        /// <param name="to">Target currency code (e.g., EUR)</param>
        /// <returns>The requested exchange rate with bid and ask prices.</returns>
        [HttpGet("{from}/{to}")]
        public async Task<IActionResult> GetExchangeRate(string from, string to)
        {
            var rate = await _service.GetRateAsync(from, to);
            return rate == null ? NotFound("Rate not found") : Ok(rate);
        }

        /// <summary>
        /// Updates an existing currency pair rate in the database.
        /// </summary>
        /// <param name="id">The pair identifier (e.g., USD-EUR)</param>
        /// <param name="dto">Updated bid and ask prices</param>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRate(string id, [FromBody] UpdateRateDto dto)
        {
            var success = await _service.UpdateRateAsync(id, dto.Bid, dto.Ask);
            return success ? NoContent() : NotFound();
        }

        /// <summary>
        /// Deletes a currency pair rate from the system.
        /// </summary>
        /// <param name="id">The pair identifier to remove</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRate(string id)
        {
            var success = await _service.DeleteRateAsync(id);
            return success ? NoContent() : NotFound();
        }

        public record UpdateRateDto(decimal Bid, decimal Ask);
    }
}
