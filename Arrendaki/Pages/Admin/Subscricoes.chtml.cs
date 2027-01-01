using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Admin;

public class SubscricoesModel(ApplicationDbContext db, ILogger<SubscricoesModel> log) : PageModel
{
    public record Linha(string Id, string? Email, string Plano, DateTime? ValidaAte);
    public List<Linha> Linhas { get; private set; } = [];
    public List<Plano> Planos { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Planos = await db.Planos.Where(p => p.PodePublicar).ToListAsync();
        var subs = await db.Subscricoes.Include(s => s.Plano).ToListAsync();

        foreach (var u in await db.Users.OrderBy(u => u.Email).ToListAsync())
        {
            var s = subs.Where(x => x.UtilizadorId == u.Id).MaxBy(x => x.ValidaAte);
            Linhas.Add(new(u.Id, u.Email, s?.Plano.Nome ?? "Grátis", s?.ValidaAte));
        }
    }

    public async Task<IActionResult> OnPostAtivarAsync(string userId, int planoId)
    {
        if (!await db.Users.AnyAsync(u => u.Id == userId) ||
            !await db.Planos.AnyAsync(p => p.Id == planoId && p.PodePublicar))
            return NotFound();

        db.Subscricoes.RemoveRange(db.Subscricoes.Where(s => s.UtilizadorId == userId));
        db.Subscricoes.Add(new Subscricao
        { UtilizadorId = userId, PlanoId = planoId, ValidaAte = DateTime.UtcNow.AddDays(30) });
        await db.SaveChangesAsync();
        log.LogInformation("{Admin} ativou o plano {Plano} para {User}", User.Identity!.Name, planoId, userId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSuspenderAsync(string userId)
    {
        var ontem = DateTime.UtcNow.AddDays(-6);   // já fora da tolerância de 5 dias
        await db.Subscricoes.Where(s => s.UtilizadorId == userId)
            .ExecuteUpdateAsync(x => x.SetProperty(s => s.ValidaAte, ontem));
        log.LogInformation("{Admin} suspendeu {User}", User.Identity!.Name, userId);
        return RedirectToPage();
    }
}