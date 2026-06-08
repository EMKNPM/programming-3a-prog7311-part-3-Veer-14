
using GLMS_API.Data;
using GLMS_API.Models;
using GLMS_API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly GLMS_AppContext _context;

    public ContractsController(GLMS_AppContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Contract>>> GetContracts(
        DateTime? startDate,
        DateTime? endDate,
        string? status)
    {
        var query = _context.Contract
            .Include(c => c.Client)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(c => c.StartDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(c => c.EndDate <= endDate);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(c => c.Status == status);

        return await query.ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Contract contract)
    {
        _context.Contract.Add(contract);

        await _context.SaveChangesAsync();

        return Ok(contract);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] string status)
    {
        var contract = await _context.Contract.FindAsync(id);

        if (contract == null)
            return NotFound();

        contract.Status = status;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Contract>> GetContract(int id)
    {
        var contract = await _context.Contract
            .Include(c => c.Client)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract == null)
            return NotFound();

        return contract;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContract(int id, Contract contract)
    {
        if (id != contract.Id)
            return BadRequest();

        _context.Entry(contract).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContract(int id)
    {
        var contract = await _context.Contract.FindAsync(id);

        if (contract == null)
            return NotFound();

        _context.Contract.Remove(contract);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}