using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Arrendaki.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel(
    SignInManager<IdentityUser> signInManager,
    UserManager<IdentityUser> userManager,
    ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Introduza o seu e-mail.")]
        [EmailAddress(ErrorMessage = "Introduza um e-mail válido.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Introduza a sua palavra-passe.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = "Manter sessão iniciada")]
        public bool RememberMe { get; set; }
    }

    public void OnGet()
    {
        if (!Url.IsLocalUrl(ReturnUrl))
            ReturnUrl = null;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ReturnUrl = Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : null;
        if (!ModelState.IsValid)
            return Page();

        var result = await signInManager.PasswordSignInAsync(
            Input.Email,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(ReturnUrl))
                return LocalRedirect(ReturnUrl);

            return LocalRedirect(await ObterDestinoPerfilAsync(Input.Email));
        }

        if (result.RequiresTwoFactor)
        {
            ReturnUrl ??= await ObterDestinoPerfilAsync(Input.Email);
            return RedirectToPage("./LoginWith2fa", new { ReturnUrl, Input.RememberMe });
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "A conta está temporariamente bloqueada. Tente novamente mais tarde.");
            return Page();
        }

        ModelState.AddModelError(string.Empty, result.IsNotAllowed
            ? "Confirme o seu endereço de e-mail antes de iniciar sessão."
            : "E-mail ou palavra-passe inválidos.");
        return Page();
    }

    private async Task<string> ObterDestinoPerfilAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException(
                "A conta autenticada não foi encontrada para determinar o perfil.");

        if (await userManager.IsInRoleAsync(user, "SuperAdmin"))
            return "/Admin";

        if (await userManager.IsInRoleAsync(user, "Proprietario"))
            return "/Imoveis";

        if (await userManager.IsInRoleAsync(user, "Utilizador"))
            return "/Visitas";

        logger.LogWarning(
            "A conta {UserId} iniciou sessão sem um perfil Arrendaki reconhecido.",
            user.Id);
        return "/";
    }
}
