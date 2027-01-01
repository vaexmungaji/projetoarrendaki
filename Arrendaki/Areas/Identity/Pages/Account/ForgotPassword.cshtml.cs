using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Arrendaki.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class ForgotPasswordModel(
    UserManager<IdentityUser> userManager,
    IEmailSender emailSender) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Introduza o seu e-mail.")]
        [EmailAddress(ErrorMessage = "Introduza um e-mail válido.")]
        public string Email { get; set; } = "";
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await userManager.FindByEmailAsync(Input.Email);
        if (user is not null && await userManager.IsEmailConfirmedAsync(user))
        {
            var code = await userManager.GeneratePasswordResetTokenAsync(user);
            var resetUrl = Url.Page(
                "./ResetPassword",
                pageHandler: null,
                values: new { code, email = user.Email },
                protocol: Request.Scheme);
            if (resetUrl is null)
                throw new InvalidOperationException("Não foi possível gerar a ligação de recuperação.");

            var safeUrl = HtmlEncoder.Default.Encode(resetUrl);
            await emailSender.SendEmailAsync(
                Input.Email,
                "Recuperação da palavra-passe",
                $"""
                <p>Recebemos um pedido para alterar a palavra-passe da sua conta Arrendaki.</p>
                <p><a href="{safeUrl}">Definir nova palavra-passe</a></p>
                <p>Se não pediu esta alteração, ignore esta mensagem.</p>
                """);
        }

        return RedirectToPage("./ForgotPasswordConfirmation");
    }
}
