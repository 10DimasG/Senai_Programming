using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Documento.Models;

namespace Documento.Pages.documentoPages;

public class IndexModel : PageModel
{
    private readonly DocumentoContext _context;

    public IndexModel(DocumentoContext context)
    {
        _context = context;
    }

    public IList<documento> Documento { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Documento = await _context.documentos.ToListAsync();
    }
}
