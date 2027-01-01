using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Arrendaki.Pages.Admin;

public class UtilizadoresModel(UserManager<IdentityUser> userManager) : PageModel
{
    public record Utilizador(string Id, string? Email, bool Proprietario, bool SuperAdmin);

    public List<Utilizador> Utilizadores { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Pesquisa { get; set; }

    public async Task OnGetAsync()
    {
        var termo = Pesquisa?.Trim();
        var consulta = userManager.Users;
        if (!string.IsNullOrWhiteSpace(termo))
            consulta = consulta.Where(u => u.Email != null && u.Email.Contains(termo));

        var utilizadores = await consulta.OrderBy(u => u.Email).ToListAsync();
        var proprietarios = (await userManager.GetUsersInRoleAsync("Proprietario"))
            .Select(u => u.Id).ToHashSet();
        var administradores = (await userManager.GetUsersInRoleAsync("SuperAdmin"))
            .Select(u => u.Id).ToHashSet();

        Utilizadores = utilizadores
            .Select(u => new Utilizador(
                u.Id,
                u.Email,
                proprietarios.Contains(u.Id),
                administradores.Contains(u.Id)))
            .ToList();
    }
}
