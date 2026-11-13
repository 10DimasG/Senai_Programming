using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.CarrosPages;

public class EditModel : PageModel
{
    private readonly VeiculosContext _context;

    public EditModel(VeiculosContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Carro Carros { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var carros = await _context.Carros.FirstOrDefaultAsync(m => m.Id == id);
        if (carros is null)
        {
            return NotFound();
        }
        Carros = carros;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Carros).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CarrosExists(Carros.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool CarrosExists(System.Guid id)
    {
        return _context.Carros.Any(e => e.Id == id);
    }
}
