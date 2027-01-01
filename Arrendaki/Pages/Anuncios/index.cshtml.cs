using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Anuncios;

public class IndexModel(ApplicationDbContext db) : PageModel
{
    public record Anuncio(Imovel Imovel, string? Foto);
    public List<Anuncio> Anuncios { get; private set; } = [];
    public List<string> Municipios { get; private set; } = [];
    public List<string> Tipologias { get; private set; } = [];

    [BindProperty(SupportsGet = true)] public string? Municipio { get; set; }
    [BindProperty(SupportsGet = true)] public string? Tipologia { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? Maximo { get; set; }

    public async Task OnGetAsync()
    {
        var limite = DateTime.UtcNow.AddDays(-5);   // mesma tolerância da subscrição

        var consulta = db.Imoveis.Where(i => i.Publicado && !i.Bloqueado && db.Subscricoes.Any(s =>
            s.UtilizadorId == i.ProprietarioId && s.Plano.PodePublicar && s.ValidaAte >= limite));

        // as opções são lidas antes de aplicar os filtros
        Municipios = await consulta.Select(i => i.Municipio).Distinct().OrderBy(m => m).ToListAsync();
        Tipologias = await consulta.Select(i => i.Tipologia).Distinct().OrderBy(t => t).ToListAsync();

        if (!string.IsNullOrWhiteSpace(Municipio))
            consulta = consulta.Where(i => i.Municipio == Municipio);
        if (!string.IsNullOrWhiteSpace(Tipologia))
            consulta = consulta.Where(i => i.Tipologia == Tipologia);
        if (Maximo is > 0)
            consulta = consulta.Where(i => i.PrecoMensal <= Maximo);

        Anuncios = await consulta
            .OrderByDescending(i => i.Id)
            .Select(i => new Anuncio(i, db.Fotografias
                .Where(f => f.ImovelId == i.Id)
                .OrderBy(f => f.Id)
                .Select(f => f.NomeFicheiro)
                .FirstOrDefault()))
            .ToListAsync();
    }

    public async Task<IActionResult> OnGetFiltrarAsync(
        string? municipio,
        string? tipologia,
        decimal? maximo)
    {
        var limite = DateTime.UtcNow.AddDays(-5);
        var consulta = db.Imoveis.Where(i => i.Publicado && !i.Bloqueado && db.Subscricoes.Any(s =>
            s.UtilizadorId == i.ProprietarioId && s.Plano.PodePublicar && s.ValidaAte >= limite));

        if (!string.IsNullOrWhiteSpace(municipio))
            consulta = consulta.Where(i => i.Municipio == municipio);
        if (!string.IsNullOrWhiteSpace(tipologia))
            consulta = consulta.Where(i => i.Tipologia == tipologia);
        if (maximo is > 0)
            consulta = consulta.Where(i => i.PrecoMensal <= maximo);

        var resultados = await consulta
            .OrderByDescending(i => i.Id)
            .Select(i => new
            {
                i.Id,
                i.Titulo,
                i.Municipio,
                i.Bairro,
                i.Tipologia,
                i.PrecoMensal,
                Foto = db.Fotografias
                    .Where(f => f.ImovelId == i.Id)
                    .OrderBy(f => f.Id)
                    .Select(f => f.NomeFicheiro)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return new JsonResult(resultados);
    }
}