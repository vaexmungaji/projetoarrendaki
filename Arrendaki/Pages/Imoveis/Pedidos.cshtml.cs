using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class PedidosModel(ApplicationDbContext db) : PageModel
{
    public List<PedidoVisita> Pedidos { get; private set; } = [];
    [TempData] public string? Aviso { get; set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        Pedidos = await db.PedidosVisita
            .Include(p => p.Imovel)
            .Where(p => p.Imovel.ProprietarioId == userId)
            .OrderByDescending(p => p.CriadoEm)
            .ToListAsync();
    }

    public Task<IActionResult> OnPostAceitarAsync(int id) =>
        AtualizarEstadoAsync(id, PedidoVisita.EstadoAceite);

    public Task<IActionResult> OnPostRejeitarAsync(int id) =>
        AtualizarEstadoAsync(id, PedidoVisita.EstadoRejeitado);

    private async Task<IActionResult> AtualizarEstadoAsync(int id, string novoEstado)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pedido = await db.PedidosVisita
            .Include(p => p.Imovel)
            .FirstOrDefaultAsync(p => p.Id == id && p.Imovel.ProprietarioId == userId);

        if (pedido is null)
            return NotFound();

        if (pedido.Estado != PedidoVisita.EstadoPendente)
        {
            Aviso = "Este pedido já foi tratado.";
            return RedirectToPage();
        }

        pedido.Estado = novoEstado;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            Aviso = "Este pedido acabou de ser tratado por outra sessão.";
            return RedirectToPage();
        }

        Aviso = novoEstado == PedidoVisita.EstadoAceite
            ? "Pedido aceite."
            : "Pedido rejeitado.";

        return RedirectToPage();
    }
}