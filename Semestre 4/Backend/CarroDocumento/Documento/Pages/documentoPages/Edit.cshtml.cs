using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Documento.Models;

namespace Documento.Pages.documentoPages;

public class EditModel : PageModel
{
    private readonly DocumentoContext _context;

    public EditModel(DocumentoContext context)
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
        Documento = documento;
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

        _context.Attach(Documento).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!documentoExists(Documento.id))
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

    private bool documentoExists(System.Guid id)
    {
        return _context.documento.Any(e => e.id == id);
    }
}
