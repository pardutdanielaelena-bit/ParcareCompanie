using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.LocuriParcare
{
    public class EditModel : PageModel
    {
        private readonly ParcareContext _context;

        public EditModel(ParcareContext context)
        {
            _context = context;
        }

        [BindProperty]
        public LocParcare LocParcare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locparcare = await _context.LocParcare.FirstOrDefaultAsync(m => m.ID == id);
            if (locparcare == null)
            {
                return NotFound();
            }
            LocParcare = locparcare;
            ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
                return Page();
            }

            _context.Attach(LocParcare).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LocParcareExists(LocParcare.ID))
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

        private bool LocParcareExists(int id)
        {
            return _context.LocParcare.Any(e => e.ID == id);
        }
    }
}