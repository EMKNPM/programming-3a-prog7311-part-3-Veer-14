using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS_App.Controllers
{
    public class CurrencyController : Controller
    {
        private readonly HttpClient _httpClient;

        public CurrencyController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("GLMS_API");
        }

        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Convert(decimal amount, string from)
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<CurrencyResult>(
                    $"api/currency/convert-to-zar?amount={amount}&from={from}");
                return View("Result", result);
            }
            catch
            {
                ModelState.AddModelError("", "Unable to connect to Currency API.");
                return View("Index");
            }
        }
    }

    public class CurrencyResult
    {
        [JsonPropertyName("originalAmount")]
        public decimal OriginalAmount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("zarAmount")]
        public decimal ZarAmount { get; set; }
    }
}