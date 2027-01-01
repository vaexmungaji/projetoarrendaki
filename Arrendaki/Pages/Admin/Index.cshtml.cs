
using Arrendaki.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Arrendaki.Pages.Admin;

public class IndexModel(
    ApplicationDbContext db,
    UserManager<IdentityUser> userManager) : PageModel
{
    public int TotalUtilizadores { get; private set; }
    public int TotalProprietarios { get; private set; }

    public int TotalImoveis { get; private set; }
    public int AnunciosPublicados { get; private set; }
    public int ImoveisBloqueados { get; private set; }
    public int ImoveisRascunho { get; private set; }

    public int SubscricoesAtivas { get; private set; }
    public int SubscricoesExpiradas { get; private set; }

    public int TotalPedidosVisita { get; private set; }
    public int TotalPlanos { get; private set; }

    public async Task OnGetAsync()
    {
        var agora = DateTime.UtcNow;
        var limiteTolerancia = agora.AddDays(-5);

        // Utilizadores
        TotalUtilizadores = await db.Users.CountAsync();

        var proprietarios = await userManager.GetUsersInRoleAsync("Proprietario");
        TotalProprietarios = proprietarios.Count;

        // Imóveis e anúncios
        TotalImoveis = await db.Imoveis.CountAsync();

        AnunciosPublicados = await db.Imoveis.CountAsync(
            i => i.Publicado && !i.Bloqueado);

        ImoveisBloqueados = await db.Imoveis.CountAsync(
            i => i.Bloqueado);

        ImoveisRascunho = await db.Imoveis.CountAsync(
            i => !i.Publicado && !i.Bloqueado);

        // Subscrições: considerar apenas a subscrição mais recente
        // de cada utilizador, respeitando os cinco dias de tolerância.
        var ultimasSubscricoes = db.Subscricoes
            .GroupBy(s => s.UtilizadorId)
            .Select(g => new
            {
                UtilizadorId = g.Key,
                ValidaAte = g.Max(s => s.ValidaAte)
            });

        SubscricoesAtivas = await ultimasSubscricoes.CountAsync(
            s => s.ValidaAte >= limiteTolerancia);

        SubscricoesExpiradas = await ultimasSubscricoes.CountAsync(
            s => s.ValidaAte < limiteTolerancia);

        // Outros dados
        TotalPedidosVisita = await db.PedidosVisita.CountAsync();
        TotalPlanos = await db.Planos.CountAsync();
    }
}
