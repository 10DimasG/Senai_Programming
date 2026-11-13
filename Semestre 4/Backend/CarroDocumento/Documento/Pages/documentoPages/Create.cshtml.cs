using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Documento.Models;

namespace Documento.Pages.documentoPages;

public class CreateModel : PageModel
{
    private readonly DocumentoContext _context;

    public CreateModel(DocumentoContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public documento Documento { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.documentos.Add(Documento);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
