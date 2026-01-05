using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<Utilizator> _signInManager;

        public LogoutModel(SignInManager<Utilizator> signInManager)
        {
            _signInManager = signInManager;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            await _signInManager.SignOutAsync();

            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage();
            }
        }
    }
}