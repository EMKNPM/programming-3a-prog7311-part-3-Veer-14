using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GLMS_App.DTOs;

namespace GLMS_App.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ServiceRequestsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("GLMS_API");
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _httpClient.GetFromJsonAsync<List<ServiceRequestDto>>("api/servicerequests");
            return View(requests ?? new List<ServiceRequestDto>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var requests = await _httpClient.GetFromJsonAsync<List<ServiceRequestDto>>("api/servicerequests");
            var item = requests?.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public async Task<IActionResult> Create()
        {
            var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>("api/contracts");
            ViewBag.ContractId = new SelectList(contracts, "Id", "Id");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestDto serviceRequest)
        {
            var response = await _httpClient.PostAsJsonAsync("api/servicerequests", serviceRequest);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>("api/contracts");
            ViewBag.ContractId = new SelectList(contracts, "Id", "Id", serviceRequest.ContractId);
            ModelState.AddModelError("", "Unable to create service request.");
            return View(serviceRequest);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var requests = await _httpClient.GetFromJsonAsync<List<ServiceRequestDto>>("api/servicerequests");
            var item = requests?.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>("api/contracts");
            ViewBag.ContractId = new SelectList(contracts, "Id", "Id", item.ContractId);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequestDto serviceRequest)
        {
            if (id != serviceRequest.Id) return NotFound();
            var response = await _httpClient.PutAsJsonAsync($"api/servicerequests/{id}", serviceRequest);
            if (!response.IsSuccessStatusCode)
            {
                var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>("api/contracts");
                ViewBag.ContractId = new SelectList(contracts, "Id", "Id", serviceRequest.ContractId);
                ModelState.AddModelError("", "Unable to update service request.");
                return View(serviceRequest);
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var requests = await _httpClient.GetFromJsonAsync<List<ServiceRequestDto>>("api/servicerequests");
            var item = requests?.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/servicerequests/{id}");
            if (!response.IsSuccessStatusCode)
                ModelState.AddModelError("", "Unable to delete service request.");
            return RedirectToAction(nameof(Index));
        }
    }
}