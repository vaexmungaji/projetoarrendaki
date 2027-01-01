using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Arrendaki.Pages;

public class PrivacyModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Privacidade");
}

