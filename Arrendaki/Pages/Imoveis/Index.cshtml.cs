using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Arrendaki.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class IndexModel(ApplicationDbContext db, SubscricaoService subscricoes) : PageModel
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

    public async Task OnGetAsync() =>
        Imoveis = await db.Imoveis.Where(i => i.ProprietarioId == UserId).ToListAsync();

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
        var imovel = await db.Imoveis.FirstOrDefaultAsync(i => i.Id == id && i.ProprietarioId == UserId);
        if (imovel is null) return NotFound();
        if (imovel.Publicado) return RedirectToPage();
        if (imovel.Bloqueado)
        {
            Mensagem = "Este anúncio foi bloqueado pela administração.";
            return RedirectToPage();
        }
        Mensagem = await subscricoes.MotivoBloqueioAsync(UserId);
        if (Mensagem is null)
        {
            imovel.Publicado = true;
            await db.SaveChangesAsync();
        }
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
        await db.Imoveis
            .Where(i => i.Id == id && i.ProprietarioId == UserId)
            .ExecuteDeleteAsync();
        return RedirectToPage();
    }
}