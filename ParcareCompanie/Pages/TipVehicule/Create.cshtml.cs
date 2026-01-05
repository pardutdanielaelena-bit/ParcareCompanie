using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.TipVehicule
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
            return Page();
        }

        [BindProperty]
        public TipVehicul TipVehicul { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.TipVehicul.Add(TipVehicul);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}