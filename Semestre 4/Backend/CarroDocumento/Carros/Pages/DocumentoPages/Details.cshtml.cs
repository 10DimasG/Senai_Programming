using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.DocumentoPages;

public class DetailsModel : PageModel
{
    private readonly VeiculosContext _context;
    public DetailsModel(VeiculosContext context)
    {
        _context = context;
    }

    public Documento Documento { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var documento = await _context.Documentos.FirstOrDefaultAsync(m => m.Id == id);
        if (documento is null)
        {
            return NotFound();
        }
        else
        {
            Documento = documento;
        }

        return Page();
    }
}
