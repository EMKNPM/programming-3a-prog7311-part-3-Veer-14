using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS_API.Models;
using GLMS_API.Data;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly GLMS_AppContext _context;

    public ClientsController(GLMS_AppContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetClients()
    {
        return await _context.Client.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _context.Client.FindAsync(id);

        if (client == null)
            return NotFound();

        return client;
    }

    [HttpPost]
    public async Task<ActionResult<Client>> Create(Client client)
    {
        _context.Client.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClient),
            new { id = client.Id },
            client);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Client client)
    {
        if (id != client.Id)
            return BadRequest();

        _context.Entry(client).State = EntityState.Modified;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _context.Client.FindAsync(id);

        if (client == null)
            return NotFound();

        _context.Client.Remove(client);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}