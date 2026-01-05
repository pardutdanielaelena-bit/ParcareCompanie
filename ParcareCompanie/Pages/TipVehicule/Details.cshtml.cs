using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.TipVehicule
{
    public class DetailsModel : PageModel
    {
        private readonly ParcareContext _context;

        public DetailsModel(ParcareContext context)
        {
            _context = context;
        }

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
    }
}