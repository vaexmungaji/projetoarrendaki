using System.Security.Claims;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class FotosModel(ApplicationDbContext db, IWebHostEnvironment env) : PageModel
{
    public int Total => Fotos.Count;
    public List<Fotografia> Fotos { get; private set; } = [];
    [TempData] public string? Mensagem { get; set; }
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnPostApagarAsync(int id, int fotoId)
    {
        if (!await EMeuAsync(id)) return NotFound();

        var foto = await db.Fotografias.FirstOrDefaultAsync(f => f.Id == fotoId && f.ImovelId == id);
        if (foto is null) return NotFound();

        System.IO.File.Delete(Path.Combine(env.WebRootPath, "uploads", foto.NomeFicheiro));
        db.Fotografias.Remove(foto);
        await db.SaveChangesAsync();
        return RedirectToPage(new { id });
    }
    private Task<bool> EMeuAsync(int id) =>
        db.Imoveis.AnyAsync(i => i.Id == id && i.ProprietarioId == UserId);

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await EMeuAsync(id)) return NotFound();
        Fotos = await db.Fotografias.Where(f => f.ImovelId == id).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, IFormFile? ficheiro)
    {
        if (!await EMeuAsync(id)) return NotFound();

        var ext = Path.GetExtension(ficheiro?.FileName ?? "").ToLowerInvariant();
        if (ficheiro is null || ficheiro.Length is 0 or > 5_000_000 || ext is not (".jpg" or ".jpeg" or ".png")
            || !await Arrendaki.Services.Ficheiros.ConteudoValidoAsync(ficheiro, ext))
            Mensagem = "Escolha uma imagem JPG ou PNG até 5 MB.";
        else if (await db.Fotografias.CountAsync(f => f.ImovelId == id) >= 10)
            Mensagem = "Máximo de 10 fotografias por imóvel.";
        else
        {
            var pasta = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(pasta);
            var nome = $"{Guid.NewGuid():N}{ext}";   // nunca usar o nome original
            await using (var destino = System.IO.File.Create(Path.Combine(pasta, nome)))
                await ficheiro.CopyToAsync(destino);

            db.Fotografias.Add(new Fotografia { ImovelId = id, NomeFicheiro = nome });
            await db.SaveChangesAsync();
            Mensagem = "Fotografia enviada.";
        }
        return RedirectToPage(new { id });
    }
}