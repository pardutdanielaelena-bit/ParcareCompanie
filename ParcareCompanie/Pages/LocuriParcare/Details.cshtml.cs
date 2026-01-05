using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.LocuriParcare
{
    public class DetailsModel : PageModel
    {
        private readonly ParcareContext _context;

        public DetailsModel(ParcareContext context)
        {
            _context = context;
        }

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
    }
}