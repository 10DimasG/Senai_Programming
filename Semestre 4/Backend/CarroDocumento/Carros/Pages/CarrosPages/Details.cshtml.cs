using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.CarrosPages;

public class DetailsModel : PageModel
{
    private readonly VeiculosContext _context;
    public DetailsModel(VeiculosContext context)
    {
        _context = context;
    }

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
}
