using System.Security.Claims;
using Arrendaki.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Imoveis;

[Authorize]
public class EditarModel(ApplicationDbContext db) : PageModel
{
    [BindProperty] public IndexModel.NovoImovel Dados { get; set; } = new();
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var i = await db.Imoveis.FirstOrDefaultAsync(x => x.Id == id && x.ProprietarioId == UserId);
        if (i is null) return NotFound();

        Dados = new()
        {
            Titulo = i.Titulo,
            PrecoMensal = i.PrecoMensal,
            Provincia = i.Provincia,
            Municipio = i.Municipio,
            Bairro = i.Bairro,
            Tipologia = i.Tipologia,
            Descricao = i.Descricao
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var i = await db.Imoveis.FirstOrDefaultAsync(x => x.Id == id && x.ProprietarioId == UserId);
        if (i is null) return NotFound();
        if (!ModelState.IsValid) return Page();

        i.Titulo = Dados.Titulo;
        i.PrecoMensal = Dados.PrecoMensal!.Value;
        i.Provincia = Dados.Provincia;
        i.Municipio = Dados.Municipio;
        i.Bairro = Dados.Bairro;
        i.Tipologia = Dados.Tipologia;
        i.Descricao = Dados.Descricao;
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}