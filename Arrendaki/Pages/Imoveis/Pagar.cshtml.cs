using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class PagarModel(ApplicationDbContext db, IWebHostEnvironment env, IConfiguration config) : PageModel
{
    [BindProperty(SupportsGet = true)] public TipoPagamento Tipo { get; set; }
    public Imovel Imovel { get; private set; } = null!;
    public bool Destaque => Tipo == TipoPagamento.Destaque;
    public decimal Valor => Destaque ? 5_000m : 10_000m;
    public bool PodePagar { get; private set; }
    public bool Pendente { get; private set; }
    public string? Rejeicao { get; private set; }
    public string Iban => config["Pagamento:Iban"] ?? "(IBAN por configurar)";
    [TempData] public string? Mensagem { get; set; }

    private async Task<bool> CarregarAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var i = await db.Imoveis.FirstOrDefaultAsync(x => x.Id == id && x.ProprietarioId == userId);
        if (i is null) return false;
        Imovel = i;

        var ultimo = await db.Pagamentos.Where(p => p.ImovelId == id && p.Tipo == Tipo)
            .OrderByDescending(p => p.Id).FirstOrDefaultAsync();
        Rejeicao = ultimo?.MotivoRejeicao;
        Pendente = Destaque
            ? ultimo is { AprovadoEm: null, MotivoRejeicao: null }
            : i.Estado == EstadoAnuncio.EmAnalise;

        var agora = DateTime.UtcNow;
        PodePagar = !i.Bloqueado && !Pendente && (Destaque
            ? i.Publicado && i.Estado == EstadoAnuncio.Publicado && i.PublicadoAte > agora
              && !(i.DestaqueAte > agora)
            : i.Estado is EstadoAnuncio.Rascunho or EstadoAnuncio.AguardaPagamento
              or EstadoAnuncio.Expirado);
        return true;
    }

    public async Task<IActionResult> OnGetAsync(int id) =>
        await CarregarAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(int id, IFormFile? ficheiro)
    {
        if (!await CarregarAsync(id)) return NotFound();
        if (!PodePagar) return RedirectToPage(new { id, Tipo });

        var ext = Path.GetExtension(ficheiro?.FileName ?? "").ToLowerInvariant();
        if (ficheiro is null || ficheiro.Length is 0 or > 5_000_000 ||
            ext is not (".pdf" or ".jpg" or ".jpeg" or ".png")
            || !await Arrendaki.Services.Ficheiros.ConteudoValidoAsync(ficheiro, ext))
        {
            Mensagem = "Envie um PDF, JPG ou PNG até 5 MB.";
            return RedirectToPage(new { id, Tipo });
        }

        var pasta = Path.Combine(env.ContentRootPath, "Privado", "comprovativos");
        Directory.CreateDirectory(pasta);
        var nome = $"{Guid.NewGuid():N}{ext}";
        await using (var destino = System.IO.File.Create(Path.Combine(pasta, nome)))
            await ficheiro.CopyToAsync(destino);

        db.Pagamentos.Add(new Pagamento
        {
            ImovelId = id,
            Tipo = Destaque ? TipoPagamento.Destaque : TipoPagamento.Anuncio,
            Valor = Valor,
            Comprovativo = nome
        });
        if (!Destaque) Imovel.Estado = EstadoAnuncio.EmAnalise;
        await db.SaveChangesAsync();
        return RedirectToPage(new { id, Tipo });
    }
}