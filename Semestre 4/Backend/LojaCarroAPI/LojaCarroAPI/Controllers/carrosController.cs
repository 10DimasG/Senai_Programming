using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LojaCarroAPI;

[Route("api/[controller]")]
[ApiController]
public class carrosController : ControllerBase
{
    private readonly LojaCarroAPIContext _context;
    public carrosController(LojaCarroAPIContext context)
    {
        _context = context;
    }

    // GET: api/carro
    [HttpGet]
    public async Task<ActionResult<IEnumerable<carro>>> Getcarro()
    {
        return await _context.carro.ToListAsync();
    }

    // GET: api/carro/5
    [HttpGet("{id}")]
    public async Task<ActionResult<carro>> Getcarro(System.Guid id)
    {
        var carro = await _context.carro.FindAsync(id);

        if (carro == null)
        {
            return NotFound();
        }

        return carro;
    }

    // PUT: api/carro/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> Putcarro(System.Guid? id, carro carro)
    {
        if (id != carro.Id)
        {
            return BadRequest();
        }

        _context.Entry(carro).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!carroExists(id))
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

    // POST: api/carro
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<carro>> Postcarro(carro carro)
    {
        _context.carro.Add(carro);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Getcarro", new { id = carro.Id }, carro);
    }

    // DELETE: api/carro/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletecarro(System.Guid? id)
    {
        var carro = await _context.carro.FindAsync(id);
        if (carro == null)
        {
            return NotFound();
        }

        _context.carro.Remove(carro);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool carroExists(System.Guid? id)
    {
        return _context.carro.Any(e => e.Id == id);
    }
}
