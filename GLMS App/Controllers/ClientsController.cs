using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using GLMS_App.DTOs;

namespace GLMS_App.Controllers
{
    public class ClientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ClientsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("GLMS_API");
        }

        // GET: Clients
        public async Task<IActionResult> Index()
        {
            var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients");
            return View(clients);
        }

        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = await _httpClient.GetFromJsonAsync<ClientDto>($"api/clients/{id}");
            if (client == null)
                return NotFound();
            return View(client);
        }

        // GET: Clients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientDto client)
        {
            var response = await _httpClient.PostAsJsonAsync("api/clients", client);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(client);
        }

        // GET: Clients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _httpClient.GetFromJsonAsync<ClientDto>($"api/clients/{id}");
            if (client == null)
                return NotFound();
            return View(client);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClientDto client)
        {
            if (id != client.Id)
                return NotFound();
            var response = await _httpClient.PutAsJsonAsync($"api/clients/{id}", client);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Unable to update client.");
                return View(client);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _httpClient.GetFromJsonAsync<ClientDto>($"api/clients/{id}");
            if (client == null)
                return NotFound();
            return View(client);
        }

        // POST: Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/clients/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Unable to delete client.");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}