using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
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
    public bool PodeSolicitar => User.Identity?.IsAuthenticated == true;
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

        if (User.Identity?.IsAuthenticated != true)
        {
            var returnUrl = Url.Page("/Anuncios/Detalhe", values: new { id });
            return RedirectToPage("/Account/Register", new { area = "Identity", returnUrl });
        }

        if (!PodeSolicitar)
        {
            ModelState.AddModelError(string.Empty, "Inicie sessão para pedir uma visita.");
            return Page();
        }

        if (Pedido.DataPreferida < DateTime.Today)
            ModelState.AddModelError("Pedido.DataPreferida", "A data não pode estar no passado.");
        if (!ModelState.IsValid) return Page();

        db.PedidosVisita.Add(new PedidoVisita
        {
            ImovelId = id,
            UtilizadorId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Nome = Pedido.Nome,
            Telefone = Pedido.Telefone,
            Mensagem = Pedido.Mensagem,
            DataPreferida = Pedido.DataPreferida!.Value
        });
        await db.SaveChangesAsync();

        Confirmacao = "Pedido enviado. Pode acompanhar o estado nesta página de pedidos.";
        return RedirectToPage(new { id });
    }

    private async Task<bool> CarregarAsync(int id)
    {
        var imovel = await db.Imoveis.Visiveis()
            .FirstOrDefaultAsync(i => i.Id == id);
        if (imovel is null) return false;

        Imovel = imovel;
        Fotos = await db.Fotografias.Where(f => f.ImovelId == id)
            .OrderBy(f => f.Id).Select(f => f.NomeFicheiro).ToListAsync();
        return true;
    }
}