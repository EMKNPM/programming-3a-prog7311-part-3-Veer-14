// IntegrationTests.cs
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace GLMS_App.Tests
{
    public class IntegrationTests
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "http://localhost:5033";

        public IntegrationTests()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            };
        }

        // =====================
        // CLIENTS
        // =====================
        [Fact]
        public async Task GetClients_ShouldReturn200()
        {
            var response = await _client.GetAsync("api/clients");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetClients_ShouldReturnNonNullJson()
        {
            var response = await _client.GetAsync("api/clients");
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
            Assert.NotEmpty(content);
        }

        [Fact]
        public async Task GetClients_ShouldReturnList()
        {
            var clients = await _client.GetFromJsonAsync<List<object>>("api/clients");
            Assert.NotNull(clients);
        }

        // =====================
        // CONTRACTS
        // =====================
        [Fact]
        public async Task GetContracts_ShouldReturn200()
        {
            var response = await _client.GetAsync("api/contracts");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetContracts_ShouldReturnNonNullJson()
        {
            var response = await _client.GetAsync("api/contracts");
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
            Assert.NotEmpty(content);
        }

        [Fact]
        public async Task GetContracts_ShouldReturnList()
        {
            var contracts = await _client.GetFromJsonAsync<List<object>>("api/contracts");
            Assert.NotNull(contracts);
        }

        // =====================
        // SERVICE REQUESTS
        // =====================
        [Fact]
        public async Task GetServiceRequests_ShouldReturn200()
        {
            var response = await _client.GetAsync("api/servicerequests");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetServiceRequests_ShouldReturnNonNullJson()
        {
            var response = await _client.GetAsync("api/servicerequests");
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
            Assert.NotEmpty(content);
        }

        // =====================
        // CURRENCY
        // =====================
        [Fact]
        public async Task CurrencyConvert_ShouldReturn200()
        {
            var response = await _client.GetAsync("api/currency/convert-to-zar?amount=100&from=USD");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CurrencyConvert_ShouldReturnCorrectStructure()
        {
            var response = await _client.GetAsync("api/currency/convert-to-zar?amount=100&from=USD");
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("zarAmount", content);
            Assert.Contains("originalAmount", content);
        }

        [Fact]
        public async Task CurrencyConvert_InvalidCurrency_ShouldReturn400()
        {
            var response = await _client.GetAsync("api/currency/convert-to-zar?amount=100&from=INVALID");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // =====================
        // 404 CHECK
        // =====================
        [Fact]
        public async Task GetNonExistentClient_ShouldReturn404()
        {
            var response = await _client.GetAsync("api/clients/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetNonExistentContract_ShouldReturn404()
        {
            var response = await _client.GetAsync("api/contracts/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}