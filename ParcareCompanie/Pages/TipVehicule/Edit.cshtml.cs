using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.TipVehicule
{
    public class EditModel : PageModel
    {
        private readonly ParcareContext _context;

        public EditModel(ParcareContext context)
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

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(TipVehicul).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipVehiculExists(TipVehicul.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool TipVehiculExists(int id)
        {
            return _context.TipVehicul.Any(e => e.ID == id);
        }
    }
}