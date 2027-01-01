using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages;

public class IndexModel(ApplicationDbContext db) : PageModel
{
    public record Destaque(Imovel Imovel, string? Foto);
    public List<Destaque> Recentes { get; private set; } = [];
    public List<string> Municipios { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var limite = DateTime.UtcNow.AddDays(-5);

        var disponiveis = db.Imoveis
            .Where(i => i.Publicado && !i.Bloqueado && db.Subscricoes.Any(s =>
                s.UtilizadorId == i.ProprietarioId && s.Plano.PodePublicar && s.ValidaAte >= limite));

        Municipios = await disponiveis.Select(i => i.Municipio)
            .Distinct().OrderBy(m => m).ToListAsync();

        Recentes = await disponiveis
            .OrderByDescending(i => i.Id)
            .Take(6)
            .Select(i => new Destaque(i, db.Fotografias
                .Where(f => f.ImovelId == i.Id).OrderBy(f => f.Id)
                .Select(f => f.NomeFicheiro).FirstOrDefault()))
            .ToListAsync();
    }
}