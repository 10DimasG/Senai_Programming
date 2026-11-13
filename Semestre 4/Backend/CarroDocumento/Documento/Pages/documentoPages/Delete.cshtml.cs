using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Documento.Models;

namespace Documento.Pages.documentoPages;

public class DeleteModel : PageModel
{
    private readonly DocumentoContext _context;

    public DeleteModel(DocumentoContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var documento = await _context.documento.FindAsync(id);
        if (documento != null)
        {
            Documento = documento;
            _context.documento.Remove(Documento);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
