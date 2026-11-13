using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.CarrosPages;

public class DeleteModel : PageModel
{
    private readonly VeiculosContext _context;

    public DeleteModel(VeiculosContext context)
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
        else
        {
            Carros = carros;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var carros = await _context.Carros.FindAsync(id);
        if (carros != null)
        {
            Carros = carros;
            _context.Carros.Remove(Carros);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
