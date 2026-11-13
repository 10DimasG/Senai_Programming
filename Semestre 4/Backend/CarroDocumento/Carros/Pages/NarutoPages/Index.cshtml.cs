using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.NarutoPages;

public class IndexModel : PageModel
{
    private readonly VeiculosContext _context;

    public IndexModel(VeiculosContext context)
    {
        _context = context;
    }

    public IList<Naruto> Naruto { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Naruto = await _context.Naruto.ToListAsync();
    }
}
