using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GLMS_App.Data;
using GLMS_App.Models;
using GLMS_App.Services;
using GLMS_App.DesignPatterns.Command;

namespace GLMS_App.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly GLMS_AppContext _context;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(GLMS_AppContext context, CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index()
        {
            var data = _context.ServiceRequest.Include(s => s.Contract);
            return View(await data.ToListAsync());
        }

        // GET: ServiceRequests/Create
        public IActionResult Create()
        {
            var activeContracts = _context.Contract
                .Where(c => c.Status != "Expired" && c.Status != "OnHold")
                .ToList();

            ViewData["ContractId"] = new SelectList(activeContracts, "Id", "Id");
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,ContractId,Description,Cost,Status")] ServiceRequest serviceRequest)
        {
            var contract = await _context.Contract
                .FirstOrDefaultAsync(c => c.Id == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "Invalid contract selected.");
            }
            else if (contract.Status == "Expired" || contract.Status == "OnHold")
            {
                ModelState.AddModelError("", "Cannot create Service Request for an inactive contract.");
            }

            if (!serviceRequest.Cost.HasValue)
            {
                ModelState.AddModelError("", "Cost is required.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // COMMAND PATTERN USED HERE
                    ICommand command = new CreateServiceRequestCommand(
                        _context,
                        serviceRequest,
                        _currencyService
                    );

                    await command.Execute();

                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Currency service is currently unavailable.");
                    return View(serviceRequest);
                }
            }

            ViewData["ContractId"] = new SelectList(_context.Contract, "Id", "Id", serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequest.FindAsync(id);
            if (serviceRequest == null) return NotFound();

            ViewData["ContractId"] = new SelectList(_context.Contract, "Id", "Id", serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,ContractId,Description,Cost,Status")] ServiceRequest serviceRequest)
        {
            if (id != serviceRequest.Id)
                return NotFound();

            if (!serviceRequest.Cost.HasValue)
            {
                ModelState.AddModelError("", "Cost is required.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    serviceRequest.CostZAR = await _currencyService
                        .ConvertUsdToZar(serviceRequest.Cost.Value);

                    _context.Update(serviceRequest);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Currency service failed.");
                }
            }

            ViewData["ContractId"] = new SelectList(_context.Contract, "Id", "Id", serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequest
                .Include(s => s.Contract)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null) return NotFound();

            return View(serviceRequest);
        }

        // POST: ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequest = await _context.ServiceRequest.FindAsync(id);

            if (serviceRequest != null)
                _context.ServiceRequest.Remove(serviceRequest);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequest
                .Include(s => s.Contract)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }
    }
}