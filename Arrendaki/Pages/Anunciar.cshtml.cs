using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Arrendaki.Pages;

[Authorize]
public class AnunciarModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : PageModel
{
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        if (!await users.IsInRoleAsync(user, "Proprietario"))
        {
            await users.AddToRoleAsync(user, "Proprietario");
            await signIn.RefreshSignInAsync(user);   // ativa o perfil sem sair da conta
        }
        return RedirectToPage("/Imoveis/Index");
    }
}