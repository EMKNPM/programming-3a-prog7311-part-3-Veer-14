using GLMS_App.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;

namespace GLMS_App.Controllers
{
    public class ContractsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ContractsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("GLMS_API");
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string status)
        {
            var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>("api/contracts");

            if (contracts == null)
                return View(new List<ContractDto>());

            if (startDate.HasValue)
                contracts = contracts.Where(c => c.StartDate >= startDate.Value).ToList();
            if (endDate.HasValue)
                contracts = contracts.Where(c => c.EndDate <= endDate.Value).ToList();
            if (!string.IsNullOrWhiteSpace(status))
                contracts = contracts.Where(c => c.Status == status).ToList();

            return View(contracts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _httpClient.GetFromJsonAsync<ContractDto>($"api/contracts/{id}");
            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> Create()
        {
            var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients");
            ViewBag.ClientId = new SelectList(clients, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractDto contract)
        {
            var response = await _httpClient.PostAsJsonAsync("api/contracts", contract);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients");
            ViewBag.ClientId = new SelectList(clients, "Id", "Name", contract.ClientId);
            ModelState.AddModelError("", "Unable to create contract.");
            return View(contract);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _httpClient.GetFromJsonAsync<ContractDto>($"api/contracts/{id}");
            if (contract == null) return NotFound();

            var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients");
            ViewBag.ClientId = new SelectList(clients, "Id", "Name", contract.ClientId);
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContractDto contract)
        {
            if (id != contract.Id) return NotFound();
            var response = await _httpClient.PutAsJsonAsync($"api/contracts/{id}", contract);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Unable to update contract.");
                return View(contract);
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _httpClient.GetFromJsonAsync<ContractDto>($"api/contracts/{id}");
            if (contract == null) return NotFound();
            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/contracts/{id}");
            if (!response.IsSuccessStatusCode)
                ModelState.AddModelError("", "Unable to delete contract.");
            return RedirectToAction(nameof(Index));
        }
    }
}