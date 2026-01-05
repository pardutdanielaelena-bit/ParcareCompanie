using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.LocuriParcare
{
    public class DeleteModel : PageModel
    {
        private readonly ParcareContext _context;

        public DeleteModel(ParcareContext context)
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

            var locparcare = await _context.LocParcare
                .Include(l => l.TipVehicul)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (locparcare == null)
            {
                return NotFound();
            }
            LocParcare = locparcare;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locparcare = await _context.LocParcare.FindAsync(id);
            if (locparcare != null)
            {
                LocParcare = locparcare;
                _context.LocParcare.Remove(LocParcare);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}