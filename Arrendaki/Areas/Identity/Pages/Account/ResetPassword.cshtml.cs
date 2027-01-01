using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Arrendaki.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class ResetPasswordModel(UserManager<IdentityUser> userManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool LinkValida { get; private set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Introduza o seu e-mail.")]
        [EmailAddress(ErrorMessage = "Introduza um e-mail válido.")]
        public string Email { get; set; } = "";

        [Required]
        public string Code { get; set; } = "";

        [Required(ErrorMessage = "Introduza uma nova palavra-passe.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "A palavra-passe deve ter pelo menos {2} caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Confirme a nova palavra-passe.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "As palavras-passe não coincidem.")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet(string? code, string? email)
    {
        Input.Code = code ?? "";
        Input.Email = email ?? "";
        LinkValida = !string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(email);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        LinkValida = !string.IsNullOrWhiteSpace(Input.Code) && !string.IsNullOrWhiteSpace(Input.Email);
        if (!LinkValida)
        {
            ModelState.AddModelError(string.Empty, "A ligação de recuperação está incompleta. Solicite uma nova ligação.");
            return Page();
        }

        if (!ModelState.IsValid)
            return Page();

        var user = await userManager.FindByEmailAsync(Input.Email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Não foi possível redefinir a palavra-passe com os dados fornecidos.");
            return Page();
        }

        var result = await userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, TraduzirErro(error));
            return Page();
        }

        return RedirectToPage("./ResetPasswordConfirmation");
    }

    private static string TraduzirErro(IdentityError error) => error.Code switch
    {
        "PasswordTooShort" => "A palavra-passe deve ter pelo menos 8 caracteres.",
        "PasswordRequiresNonAlphanumeric" => "A palavra-passe deve incluir pelo menos um símbolo.",
        "PasswordRequiresDigit" => "A palavra-passe deve incluir pelo menos um número.",
        "PasswordRequiresLower" => "A palavra-passe deve incluir pelo menos uma letra minúscula.",
        "PasswordRequiresUpper" => "A palavra-passe deve incluir pelo menos uma letra maiúscula.",
        "PasswordRequiresUniqueChars" => "A palavra-passe deve conter mais caracteres diferentes.",
        _ => error.Description
    };
}
