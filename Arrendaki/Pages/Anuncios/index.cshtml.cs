using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Anuncios;

public class IndexModel(ApplicationDbContext db) : PageModel
{
    public record Anuncio(Imovel Imovel, string? Foto);
    public List<Anuncio> Anuncios { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var limite = DateTime.UtcNow.AddDays(-5);   // mesma tolerância da subscrição

        Anuncios = await db.Imoveis
            .Where(i => i.Publicado && db.Subscricoes.Any(s =>
                s.UtilizadorId == i.ProprietarioId && s.Plano.PodePublicar && s.ValidaAte >= limite))
            .OrderByDescending(i => i.Id)
            .Select(i => new Anuncio(i, db.Fotografias
                .Where(f => f.ImovelId == i.Id)
                .OrderBy(f => f.Id)
                .Select(f => f.NomeFicheiro)
                .FirstOrDefault()))
            .ToListAsync();
    }
}