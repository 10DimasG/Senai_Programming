using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.NarutoPages;

public class DeleteModel : PageModel
{
    private readonly VeiculosContext _context;

    public DeleteModel(VeiculosContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Naruto Naruto { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var naruto = await _context.Naruto.FirstOrDefaultAsync(m => m.Id == id);
        if (naruto is null)
        {
            return NotFound();
        }
        else
        {
            Naruto = naruto;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var naruto = await _context.Naruto.FindAsync(id);
        if (naruto != null)
        {
            Naruto = naruto;
            _context.Naruto.Remove(Naruto);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
