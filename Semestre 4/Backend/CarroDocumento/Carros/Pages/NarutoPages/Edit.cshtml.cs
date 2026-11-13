using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Veiculos.Models;

namespace Veiculos.Pages.NarutoPages;

public class EditModel : PageModel
{
    private readonly VeiculosContext _context;

    public EditModel(VeiculosContext context)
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
        Naruto = naruto;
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

        _context.Attach(Naruto).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!NarutoExists(Naruto.Id))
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

    private bool NarutoExists(System.Guid id)
    {
        return _context.Naruto.Any(e => e.Id == id);
    }
}
