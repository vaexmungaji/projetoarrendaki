using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Arrendaki.Pages.Visitas;

public class IndexModel(ApplicationDbContext db) : PageModel
{
    public List<PedidoVisita> Pedidos { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Pedidos = await db.PedidosVisita
            .Include(p => p.Imovel)
            .Where(p => p.UtilizadorId == userId)
            .OrderByDescending(p => p.CriadoEm)
            .ToListAsync();

        var respostasNovas = Pedidos
            .Where(p => p.Estado != PedidoVisita.EstadoPendente && !p.RespostaVisualizada)
            .ToList();
        if (respostasNovas.Count > 0)
        {
            foreach (var pedido in respostasNovas)
                pedido.RespostaVisualizada = true;

            await db.SaveChangesAsync();
        }
    }
}
