using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Admin;

public class PagamentosModel(ApplicationDbContext db, IWebHostEnvironment env) : PageModel
{
    public List<Pagamento> Pendentes { get; private set; } = [];

    private IQueryable<Pagamento> EmAnalise => db.Pagamentos.Include(p => p.Imovel)
        .Where(p => p.AprovadoEm == null && p.MotivoRejeicao == null &&
            (p.Tipo == TipoPagamento.Destaque || p.Imovel.Estado == EstadoAnuncio.EmAnalise));

    public async Task OnGetAsync() =>
        Pendentes = await EmAnalise.OrderBy(p => p.CriadoEm).ToListAsync();

    public async Task<IActionResult> OnGetComprovativoAsync(int id)
    {
        var p = await db.Pagamentos.FindAsync(id);
        if (p?.Comprovativo is null) return NotFound();

        var caminho = Path.Combine(env.ContentRootPath, "Privado", "comprovativos", p.Comprovativo);
        if (!System.IO.File.Exists(caminho)) return NotFound();

        var tipo = Path.GetExtension(caminho) switch
        { ".pdf" => "application/pdf", ".png" => "image/png", _ => "image/jpeg" };
        return PhysicalFile(caminho, tipo);
    }

    public async Task<IActionResult> OnPostAprovarAsync(int id)
    {
        var p = await EmAnalise.FirstOrDefaultAsync(x => x.Id == id);
        if (p is null || p.Imovel.Bloqueado) return RedirectToPage();

        p.AprovadoEm = DateTime.UtcNow;
        if (p.Tipo == TipoPagamento.Destaque)
        {
            // anúncio já não está visível: não aprovar, o admin deve rejeitar
            if (p.Imovel.Estado != EstadoAnuncio.Publicado || !(p.Imovel.PublicadoAte > DateTime.UtcNow))
                return RedirectToPage();
            p.Imovel.DestaqueAte = DateTime.UtcNow.AddDays(7);
        }
        else
        {
            p.Imovel.Estado = EstadoAnuncio.Publicado;
            p.Imovel.Publicado = true;
            p.Imovel.PublicadoAte = DateTime.UtcNow.AddDays(60);
        }
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRejeitarAsync(int id, string? motivo)
    {
        var p = await EmAnalise.FirstOrDefaultAsync(x => x.Id == id);
        if (p is null || string.IsNullOrWhiteSpace(motivo)) return RedirectToPage();

        p.MotivoRejeicao = motivo.Trim();
        if (p.Tipo == TipoPagamento.Anuncio) p.Imovel.Estado = EstadoAnuncio.AguardaPagamento;
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
}