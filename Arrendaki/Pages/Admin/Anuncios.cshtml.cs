using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Admin;

public class AnunciosModel(ApplicationDbContext db) : PageModel
{
    public List<Imovel> Imoveis { get; private set; } = [];

    public async Task OnGetAsync() =>
        Imoveis = await db.Imoveis.OrderByDescending(i => i.Id).ToListAsync();

    public async Task<IActionResult> OnPostAlternarAsync(int id)
    {
        var imovel = await db.Imoveis.FindAsync(id);
        if (imovel is null) return NotFound();

        imovel.Bloqueado = !imovel.Bloqueado;
        if (imovel.Bloqueado) imovel.Publicado = false;
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
}