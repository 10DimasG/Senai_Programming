using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.CarrosPages;

public class IndexModel : PageModel
{
    private readonly VeiculosContext _context;

    public IndexModel(VeiculosContext context)
    {
        _context = context;
    }

    public IList<Carro> Carros { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Carros = await _context.Carros.ToListAsync();
    }
}
