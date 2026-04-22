using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using GLMS_App.Data;
using GLMS_App.Models;
using GLMS_App.DesignPatterns.AbstractFactory;
using GLMS_App.DesignPatterns.Decorator;
using GLMS_App.Services;

namespace GLMS_App.Controllers
{
    public class ContractsController : Controller
    {
        private readonly GLMS_AppContext _context;
        private readonly FileService _fileService;

        public ContractsController(GLMS_AppContext context)
        {
            _context = context;
            _fileService = new FileService();
        }

        // GET: Contracts
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string status)
        {
            var contracts = _context.Contract
                .Include(c => c.Client)
                .AsQueryable();

            if (startDate.HasValue)
                contracts = contracts.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                contracts = contracts.Where(c => c.EndDate <= endDate.Value);

            if (!string.IsNullOrEmpty(status))
                contracts = contracts.Where(c => c.Status == status);

            return View(await contracts.ToListAsync());
        }

        // GET: Details (FIXED - THIS WAS MISSING)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var contract = await _context.Contract
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Client, "Id", "Id");
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Contract contract,
            IFormFile file,
            bool Insurance,
            bool Express)
        {
            if (file != null && file.Length > 0)
            {
                if (!_fileService.IsPdf(file.ContentType))
                {
                    ModelState.AddModelError("", "Only PDF files are allowed.");
                }
                else
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    contract.FilePath = fileName;
                }
            }

            if (!ModelState.IsValid)
            {
                ViewData["ClientId"] = new SelectList(_context.Client, "Id", "Id", contract.ClientId);
                return View(contract);
            }

            contract.ServiceLevel = contract.ServiceLevel?.Trim();

            if (contract.ServiceLevel != "Local" && contract.ServiceLevel != "International")
            {
                ModelState.AddModelError("", "Invalid service level.");
                ViewData["ClientId"] = new SelectList(_context.Client, "Id", "Id", contract.ClientId);
                return View(contract);
            }

            IContractFactory factory = contract.ServiceLevel switch
            {
                "Local" => new LocalContractFactory(),
                "International" => new InternationalContractFactory(),
                _ => null
            };

            if (factory == null)
            {
                ModelState.AddModelError("", "Factory error.");
                ViewData["ClientId"] = new SelectList(_context.Client, "Id", "Id", contract.ClientId);
                return View(contract);
            }

            var newContract = factory.CreateContract();

            newContract.ClientId = contract.ClientId;
            newContract.StartDate = contract.StartDate;
            newContract.EndDate = contract.EndDate;
            newContract.Status = contract.Status;
            newContract.FilePath = contract.FilePath;
            newContract.ServiceLevel = contract.ServiceLevel;

            IContractComponent decorated = new BaseContract();

            if (Insurance)
                decorated = new InsuranceDecorator(decorated);

            if (Express)
                decorated = new ExpressDeliveryDecorator(decorated);

            decimal cost = decorated.GetCost();

            _context.Add(newContract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contract.FindAsync(id);
            if (contract == null) return NotFound();

            ViewData["ClientId"] = new SelectList(_context.Client, "Id", "Id", contract.ClientId);
            return View(contract);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract, IFormFile file)
        {
            if (id != contract.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["ClientId"] = new SelectList(_context.Client, "Id", "Id", contract.ClientId);
                return View(contract);
            }

            if (file != null && file.Length > 0)
            {
                if (!_fileService.IsPdf(file.ContentType))
                {
                    ModelState.AddModelError("", "Only PDF files are allowed.");
                    return View(contract);
                }

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                contract.FilePath = fileName;
            }

            _context.Update(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var contract = await _context.Contract
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contract.FindAsync(id);

            if (contract == null)
                return NotFound();

            // OPTIONAL: delete file from wwwroot
            if (!string.IsNullOrEmpty(contract.FilePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files", contract.FilePath);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Contract.Remove(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}