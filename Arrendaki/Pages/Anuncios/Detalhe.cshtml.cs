using System.ComponentModel.DataAnnotations;
using Arrendaki.Data;
using Arrendaki.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Pages.Anuncios;

public class DetalheModel(ApplicationDbContext db) : PageModel
{
    public Imovel Imovel { get; private set; } = null!;
    public List<string> Fotos { get; private set; } = [];
    [TempData] public string? Confirmacao { get; set; }
    [BindProperty] public NovoPedido Pedido { get; set; } = new();

    public class NovoPedido
    {
        [Required(ErrorMessage = "Indique o nome."), MaxLength(100)]
        public string Nome { get; set; } = "";
        [Required(ErrorMessage = "Indique o telefone."), MaxLength(20), Phone(ErrorMessage = "Telefone inválido.")]
        public string Telefone { get; set; } = "";
        [MaxLength(500)] public string? Mensagem { get; set; }
        [Required(ErrorMessage = "Escolha a data.")] public DateTime? DataPreferida { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id) =>
        await CarregarAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!await CarregarAsync(id)) return NotFound();

        if (Pedido.DataPreferida < DateTime.Today)
            ModelState.AddModelError("Pedido.DataPreferida", "A data não pode estar no passado.");
        if (!ModelState.IsValid) return Page();

        db.PedidosVisita.Add(new PedidoVisita
        {
            ImovelId = id,
            Nome = Pedido.Nome,
            Telefone = Pedido.Telefone,
            Mensagem = Pedido.Mensagem,
            DataPreferida = Pedido.DataPreferida!.Value
        });
        await db.SaveChangesAsync();

        Confirmacao = "Pedido enviado. O proprietário irá contactá-lo.";
        return RedirectToPage(new { id });
    }

    private async Task<bool> CarregarAsync(int id)
    {
        var limite = DateTime.UtcNow.AddDays(-5);

        var imovel = await db.Imoveis.FirstOrDefaultAsync(i =>
            i.Id == id && i.Publicado && db.Subscricoes.Any(s =>
                s.UtilizadorId == i.ProprietarioId && s.Plano.PodePublicar && s.ValidaAte >= limite));
        if (imovel is null) return false;

        Imovel = imovel;
        Fotos = await db.Fotografias.Where(f => f.ImovelId == id)
            .OrderBy(f => f.Id).Select(f => f.NomeFicheiro).ToListAsync();
        return true;
    }
}