using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class IndexModel(ApplicationDbContext db) : PageModel
{
    public List<Imovel> Imoveis { get; private set; } = [];
    [TempData] public string? Mensagem { get; set; }
    [BindProperty] public NovoImovel Novo { get; set; } = new();
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public class NovoImovel
    {
        [Required, MaxLength(150)] public string Titulo { get; set; } = "";
        [Required, Range(1, 999999999999d)] public decimal? PrecoMensal { get; set; }
        [Required, MaxLength(50)] public string Provincia { get; set; } = "";
        [Required, MaxLength(80)] public string Municipio { get; set; } = "";
        [Required, MaxLength(80)] public string Bairro { get; set; } = "";
        [Required, MaxLength(10)] public string Tipologia { get; set; } = "";
        [Required, MaxLength(2000)] public string Descricao { get; set; } = "";
    }

    public Dictionary<int, string> Rejeicoes { get; private set; } = [];

    public async Task OnGetAsync()
    {
        // passa a "Expirado" o que já ultrapassou os 60 dias
        await db.Imoveis
            .Where(i => i.ProprietarioId == UserId && i.Estado == EstadoAnuncio.Publicado
                        && i.PublicadoAte <= DateTime.UtcNow)
            .ExecuteUpdateAsync(s => s
                .SetProperty(i => i.Estado, EstadoAnuncio.Expirado)
                .SetProperty(i => i.Publicado, false));

        Imoveis = await db.Imoveis
            .Where(i => i.ProprietarioId == UserId && i.Estado != EstadoAnuncio.Arquivado)
            .ToListAsync();

        var rejeitados = await db.Pagamentos
            .Where(p => p.Imovel.ProprietarioId == UserId && p.MotivoRejeicao != null
                        && p.Imovel.Estado == EstadoAnuncio.AguardaPagamento)
            .OrderBy(p => p.Id)
            .ToListAsync();

        foreach (var p in rejeitados) Rejeicoes[p.ImovelId] = p.MotivoRejeicao!;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        db.Imoveis.Add(new Imovel
        {
            ProprietarioId = UserId,
            Titulo = Novo.Titulo,
            PrecoMensal = Novo.PrecoMensal!.Value,
            Provincia = Novo.Provincia,
            Municipio = Novo.Municipio,
            Bairro = Novo.Bairro,
            Tipologia = Novo.Tipologia,
            Descricao = Novo.Descricao
        });
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostPublicarAsync(int id)
    {
        await db.Imoveis
            .Where(i => i.Id == id && i.ProprietarioId == UserId && !i.Bloqueado
                && i.Estado == EstadoAnuncio.Publicado && i.PublicadoAte > DateTime.UtcNow)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.Publicado, true));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDespublicarAsync(int id)
    {
        await db.Imoveis
            .Where(i => i.Id == id && i.ProprietarioId == UserId)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.Publicado, false));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostApagarAsync(int id)
    {
        var imovel = await db.Imoveis.FirstOrDefaultAsync(i => i.Id == id && i.ProprietarioId == UserId);
        if (imovel is null) return NotFound();

        var pagamentos = db.Pagamentos.Where(p => p.ImovelId == id);

        var pendente = imovel.Estado == EstadoAnuncio.EmAnalise || await pagamentos.AnyAsync(p =>
            p.Tipo == TipoPagamento.Destaque && p.AprovadoEm == null && p.MotivoRejeicao == null);
        if (pendente)
        {
            Mensagem = "Há um pagamento em análise. Aguarde a decisão antes de apagar o imóvel.";
            return RedirectToPage();
        }

        if (await pagamentos.AnyAsync())
        {
            imovel.Estado = EstadoAnuncio.Arquivado;
            imovel.Publicado = false;
            imovel.DestaqueAte = null;
        }
        else
        {
            db.Imoveis.Remove(imovel);
        }
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
    public async Task<IActionResult> OnPostArrendadoAsync(int id)
    {
        await db.Imoveis
            .Where(i => i.Id == id && i.ProprietarioId == UserId
                        && i.Estado == EstadoAnuncio.Publicado)
            .ExecuteUpdateAsync(s => s
                .SetProperty(i => i.Estado, EstadoAnuncio.Arrendado)
                .SetProperty(i => i.Publicado, false)
                .SetProperty(i => i.PublicadoAte, (DateTime?)null)
                .SetProperty(i => i.DestaqueAte, (DateTime?)null));
        return RedirectToPage();
    }
}