using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.NarutoPages;

public class DetailsModel : PageModel
{
    private readonly VeiculosContext _context;
    public DetailsModel(VeiculosContext context)
    {
        _context = context;
    }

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
}
