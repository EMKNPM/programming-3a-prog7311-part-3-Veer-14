using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace GLMS_API.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;

        // Cache variables
        private Dictionary<string, decimal>? _cachedRates;
        private DateTime _lastFetched;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Get all exchange rates (cached)
        public async Task<Dictionary<string, decimal>> GetRates()
        {
            try
            {
                
                if (_cachedRates != null && (DateTime.Now - _lastFetched).Minutes < 30)
                {
                    return _cachedRates;
                }

                var response = await _httpClient.GetStringAsync(
                    "https://api.exchangerate-api.com/v4/latest/USD");

                var data = JObject.Parse(response);

                _cachedRates = data["rates"]
                    .ToObject<Dictionary<string, decimal>>();

                _lastFetched = DateTime.Now;

                return _cachedRates!;
            }
            catch
            {
                if (_cachedRates != null)
                    return _cachedRates;

                throw new Exception("Failed to fetch exchange rates.");
            }
        }

        // Convert USD → ANY currency
        public async Task<decimal> ConvertUsd(decimal amount, string currency)
        {
            var rates = await GetRates();

            if (!rates.ContainsKey(currency))
                throw new Exception("Unsupported currency.");

            return Math.Round(amount * rates[currency], 2);
        }

        // Keep your original method (used by controller)
        public async Task<decimal> ConvertUsdToZar(decimal usdAmount)
        {
            return await ConvertUsd(usdAmount, "ZAR");
        }
    }
}