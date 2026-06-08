using GLMS_API.Data;
using GLMS_API.Models;
using GLMS_API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ServiceRequestsController : ControllerBase
{
    private readonly GLMS_AppContext _context;
    private readonly CurrencyService _currencyService;

    public ServiceRequestsController(
        GLMS_AppContext context,
        CurrencyService currencyService)
    {
        _context = context;
        _currencyService = currencyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> Get()
    {
        return await _context.ServiceRequest
            .Include(x => x.Contract)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ServiceRequest request)
    {
        var contract = await _context.Contract
            .FirstOrDefaultAsync(c => c.Id == request.ContractId);

        if (contract == null)
            return BadRequest();

        if (contract.Status == "Expired" ||
            contract.Status == "OnHold")
        {
            return BadRequest(
                "Cannot create request for inactive contract");
        }

        request.CostZAR =
            await _currencyService.ConvertUsdToZar(
                Convert.ToDecimal(request.Cost));

        _context.ServiceRequest.Add(request);

        await _context.SaveChangesAsync();

        return Ok(request);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceRequest>> GetById(int id)
    {
        var request = await _context.ServiceRequest
            .Include(x => x.Contract)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            return NotFound();

        return request;
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ServiceRequest request)
    {
        if (id != request.Id)
            return BadRequest();

        _context.Entry(request).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await _context.ServiceRequest.FindAsync(id);

        if (request == null)
            return NotFound();

        _context.ServiceRequest.Remove(request);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}