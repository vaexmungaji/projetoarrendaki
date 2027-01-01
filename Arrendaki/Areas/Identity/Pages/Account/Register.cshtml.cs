using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Arrendaki.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(
    UserManager<IdentityUser> userManager,
    IEmailSender emailSender,
    ILogger<RegisterModel> logger) : PageModel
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

        [Required(ErrorMessage = "Introduza uma palavra-passe.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "A palavra-passe deve ter pelo menos {2} caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Confirme a palavra-passe.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "As palavras-passe não coincidem.")]
        public string ConfirmPassword { get; set; } = "";

        [Display(Name = "Aceito os termos")]
        public bool AceitaTermos { get; set; }
    }

    public void OnGet() => ReturnUrl ??= Url.Content("~/");

    public async Task<IActionResult> OnPostAsync()
    {
        ReturnUrl ??= Url.Content("~/");
        if (!Input.AceitaTermos)
            ModelState.AddModelError("Input.AceitaTermos",
                "Para criar a conta tem de aceitar os Termos de Uso.");

        if (!ModelState.IsValid)
            return Page();

        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email };
        var result = await userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, TraduzirErro(error));
            return Page();
        }

        var claimResult = await userManager.AddClaimAsync(user, new System.Security.Claims.Claim(
            "TermosAceites", DateTime.UtcNow.ToString("O")));
        if (!claimResult.Succeeded)
        {
            logger.LogError("Não foi possível guardar a aceitação dos termos para a conta {UserId}.", user.Id);
            foreach (var error in claimResult.Errors)
                ModelState.AddModelError(string.Empty, TraduzirErro(error));
            return Page();
        }

        var roleResult = await userManager.AddToRoleAsync(user, "Utilizador");
        if (!roleResult.Succeeded)
        {
            logger.LogError("Não foi possível atribuir o perfil Utilizador à nova conta {UserId}.", user.Id);
            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, TraduzirErro(error));
            return Page();
        }

        var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationUrl = Url.Page(
            "./ConfirmEmail",
            pageHandler: null,
            values: new { userId = user.Id, code, returnUrl = ReturnUrl },
            protocol: Request.Scheme);
        if (confirmationUrl is null)
            throw new InvalidOperationException("Não foi possível gerar a ligação de confirmação.");

        var safeUrl = HtmlEncoder.Default.Encode(confirmationUrl);
        await emailSender.SendEmailAsync(
            Input.Email,
            "Confirme o seu endereço de e-mail",
            $"""
            <p>Foi criada uma conta Arrendaki com este endereço de e-mail.</p>
            <p><a href="{safeUrl}">Confirmar endereço de e-mail</a></p>
            """);

        return RedirectToPage("./RegisterConfirmation", new { email = Input.Email });
    }

    private static string TraduzirErro(IdentityError error) => error.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Já existe uma conta associada a este e-mail.",
        "InvalidEmail" => "O endereço de e-mail não é válido.",
        "PasswordTooShort" => "A palavra-passe deve ter pelo menos 8 caracteres.",
        "PasswordRequiresNonAlphanumeric" => "A palavra-passe deve incluir pelo menos um símbolo.",
        "PasswordRequiresDigit" => "A palavra-passe deve incluir pelo menos um número.",
        "PasswordRequiresLower" => "A palavra-passe deve incluir pelo menos uma letra minúscula.",
        "PasswordRequiresUpper" => "A palavra-passe deve incluir pelo menos uma letra maiúscula.",
        "PasswordRequiresUniqueChars" => "A palavra-passe deve conter mais caracteres diferentes.",
        _ => error.Description
    };
}
