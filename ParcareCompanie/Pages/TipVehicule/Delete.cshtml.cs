using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.TipVehicule
{
    public class DeleteModel : PageModel
    {
        private readonly ParcareContext _context;

        public DeleteModel(ParcareContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TipVehicul TipVehicul { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipvehicul = await _context.TipVehicul.FirstOrDefaultAsync(m => m.ID == id);

            if (tipvehicul == null)
            {
                return NotFound();
            }
            TipVehicul = tipvehicul;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipvehicul = await _context.TipVehicul.FindAsync(id);
            if (tipvehicul != null)
            {
                TipVehicul = tipvehicul;
                _context.TipVehicul.Remove(TipVehicul);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}