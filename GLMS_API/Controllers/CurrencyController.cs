using GLMS_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly CurrencyService _currencyService;

        public CurrencyController(CurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpGet("convert-to-zar")]
        public async Task<IActionResult> ConvertToZar(decimal amount, string from)
        {
            try
            {
                var rates = await _currencyService.GetRates();

                if (!rates.ContainsKey(from) || !rates.ContainsKey("ZAR"))
                    return BadRequest("Invalid currency.");

                decimal zar;

                if (from == "ZAR")
                {
                    zar = amount;
                }
                else
                {
                    decimal usdAmount = amount / rates[from];
                    zar = usdAmount * rates["ZAR"];
                }

                return Ok(new
                {
                    OriginalAmount = amount,
                    Currency = from,
                    ZarAmount = Math.Round(zar, 2)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Currency conversion failed: {ex.Message}");
            }
        }
    }
}