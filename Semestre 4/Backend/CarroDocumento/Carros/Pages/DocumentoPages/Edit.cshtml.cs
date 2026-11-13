using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.DocumentoPages;

public class EditModel : PageModel
{
    private readonly VeiculosContext _context;

    public EditModel(VeiculosContext context)
    {
        _context = context;
    }

    [BindProperty]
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
            if (!DocumentoExists(Documento.Id))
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

    private bool DocumentoExists(System.Guid id)
    {
        return _context.Documentos.Any(e => e.Id == id);
    }
}
