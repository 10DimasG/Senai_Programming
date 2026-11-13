using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.DocumentoPages;

public class CreateModel : PageModel
{
    private readonly VeiculosContext _context;

    public CreateModel(VeiculosContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Documento Documento { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Documentos.Add(Documento);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
