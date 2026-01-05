using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.Utilizatori
{
    public class DeleteModel : PageModel
    {
        private readonly UserManager<Utilizator> _userManager;
        private readonly ParcareContext _context;

        public DeleteModel(UserManager<Utilizator> userManager, ParcareContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [BindProperty]
        public Utilizator Utilizator { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilizator = await _userManager.FindByIdAsync(id);
            if (utilizator == null)
            {
                return NotFound();
            }

            if (utilizator.TipVehiculID != null)
            {
                utilizator.TipVehicul = await _context.TipVehicul.FindAsync(utilizator.TipVehiculID);
            }

            Utilizator = utilizator;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilizator = await _userManager.FindByIdAsync(id);
            if (utilizator != null)
            {
                await _userManager.DeleteAsync(utilizator);
            }

            return RedirectToPage("./Index");
        }
    }
}