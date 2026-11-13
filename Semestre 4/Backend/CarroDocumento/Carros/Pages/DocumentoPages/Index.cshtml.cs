using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.DocumentoPages;

public class IndexModel : PageModel
{
    private readonly VeiculosContext _context;

    public IndexModel(VeiculosContext context)
    {
        _context = context;
    }

    public IList<Documento> Documento { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Documento = await _context.Documentos.ToListAsync();
    }
}
