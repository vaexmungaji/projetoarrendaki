using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class PedidosModel(ApplicationDbContext db) : PageModel
{
    public List<PedidoVisita> Pedidos { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        Pedidos = await db.PedidosVisita
            .Include(p => p.Imovel)
            .Where(p => p.Imovel.ProprietarioId == userId)
            .OrderByDescending(p => p.CriadoEm)
            .ToListAsync();
    }
}