using Arrendaki.Data;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Services;

public class SubscricaoService(ApplicationDbContext db)
{
    private const int DiasTolerancia = 5;

    // Devolve null se pode publicar; caso contrário, o motivo.
    public async Task<string?> MotivoBloqueioAsync(string userId)
    {
        var limiteData = DateTime.UtcNow.AddDays(-DiasTolerancia);
        var plano = await db.Subscricoes
            .Where(s => s.UtilizadorId == userId && s.ValidaAte >= limiteData)
            .OrderByDescending(s => s.ValidaAte)
            .Select(s => s.Plano)
            .FirstOrDefaultAsync();

        if (plano is null || !plano.PodePublicar)
            return "O plano Grátis não permite anunciar. Subscreva um plano para publicar.";

        var publicados = await db.Imoveis.CountAsync(i => i.ProprietarioId == userId && i.Publicado);
        return publicados >= plano.LimiteImoveis
            ? $"Atingiu o limite de {plano.LimiteImoveis} imóveis do seu plano."
            : null;
    }
}
