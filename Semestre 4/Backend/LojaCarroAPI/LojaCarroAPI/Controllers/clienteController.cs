using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LojaCarroAPI;

[Route("api/[controller]")]
[ApiController]
public class clienteController : ControllerBase
{
    private readonly LojaCarroAPIContext _context;
    public clienteController(LojaCarroAPIContext context)
    {
        _context = context;
    }

    // GET: api/cliente
    [HttpGet]
    public async Task<ActionResult<IEnumerable<cliente>>> Getcliente()
    {
        return await _context.cliente.ToListAsync();
    }

    // GET: api/cliente/5
    [HttpGet("{id}")]
    public async Task<ActionResult<cliente>> Getcliente(System.Guid id)
    {
        var cliente = await _context.cliente.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        return cliente;
    }

    // PUT: api/cliente/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> Putcliente(System.Guid? id, cliente cliente)
    {
        if (id != cliente.Id)
        {
            return BadRequest();
        }

        _context.Entry(cliente).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!clienteExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/cliente
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<cliente>> Postcliente(cliente cliente)
    {
        _context.cliente.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Getcliente", new { id = cliente.Id }, cliente);
    }

    // DELETE: api/cliente/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletecliente(System.Guid? id)
    {
        var cliente = await _context.cliente.FindAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        _context.cliente.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool clienteExists(System.Guid? id)
    {
        return _context.cliente.Any(e => e.Id == id);
    }
}
