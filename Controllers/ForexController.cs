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

        [HttpGet("{from}/{to}")]
        public async Task<IActionResult> GetExchangeRate(string from, string to)
        {
            var rate = await _service.GetRateAsync(from, to);
            return rate == null ? NotFound("Rate not found") : Ok(rate);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRate(string id, [FromBody] UpdateRateDto dto)
        {
            var success = await _service.UpdateRateAsync(id, dto.Bid, dto.Ask);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRate(string id)
        {
            var success = await _service.DeleteRateAsync(id);
            return success ? NoContent() : NotFound();
        }

        public record UpdateRateDto(decimal Bid, decimal Ask);
    }
}
