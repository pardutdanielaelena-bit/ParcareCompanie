using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.Utilizatori
{
    public class EditModel : PageModel
    {
        private readonly UserManager<Utilizator> _userManager;
        private readonly ParcareContext _context;

        public EditModel(UserManager<Utilizator> userManager, ParcareContext context)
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
            Utilizator = utilizator;
            ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var utilizator = await _userManager.FindByIdAsync(Utilizator.Id);
            if (utilizator == null)
            {
                return NotFound();
            }

            utilizator.Nume = Utilizator.Nume;
            utilizator.Prenume = Utilizator.Prenume;
            utilizator.NrInmatriculare = Utilizator.NrInmatriculare;
            utilizator.TipVehiculID = Utilizator.TipVehiculID;

            var result = await _userManager.UpdateAsync(utilizator);

            if (result.Succeeded)
            {
                return RedirectToPage("./Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
            return Page();
        }
    }
}