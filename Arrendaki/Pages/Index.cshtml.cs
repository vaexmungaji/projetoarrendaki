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
        var disponiveis = db.Imoveis.Visiveis();

        Municipios = await disponiveis.Select(i => i.Municipio)
            .Distinct().OrderBy(m => m).ToListAsync();

        Recentes = await db.Imoveis
            .Visiveis()
            .OrderByDescending(i => i.DestaqueAte > DateTime.UtcNow)
            .ThenByDescending(i => i.Id)
            .Take(6)
            .Select(i => new Destaque(i, db.Fotografias
                .Where(f => f.ImovelId == i.Id).OrderBy(f => f.Id)
                .Select(f => f.NomeFicheiro).FirstOrDefault()))
            .ToListAsync();
    }
}