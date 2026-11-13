using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Documento.Models;

namespace Documento.Pages.documentoPages;

public class DetailsModel : PageModel
{
    private readonly DocumentoContext _context;
    public DetailsModel(DocumentoContext context)
    {
        _context = context;
    }

    public documento Documento { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var documento = await _context.documentos.FirstOrDefaultAsync(m => m.id == id);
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
