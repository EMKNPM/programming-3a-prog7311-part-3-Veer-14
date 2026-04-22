using Microsoft.AspNetCore.Mvc;
using GLMS_App.Services;
using System.Threading.Tasks;

namespace GLMS_App.Controllers
{
    [Route("api/currency")]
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
            var rates = await _currencyService.GetRates();

            if (!rates.ContainsKey(from) || !rates.ContainsKey("ZAR"))
                return BadRequest("Invalid currency");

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

            return Ok(new { zar = Math.Round(zar, 2) });
        }
    }
}