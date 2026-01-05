using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.LocuriParcare
{
    public class CreateModel : PageModel
    {
        private readonly ParcareContext _context;

        public CreateModel(ParcareContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
            return Page();
        }

        [BindProperty]
        public LocParcare LocParcare { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
                return Page();
            }

            _context.LocParcare.Add(LocParcare);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}