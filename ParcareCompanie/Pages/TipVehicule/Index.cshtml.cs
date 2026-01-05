using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.TipVehicule
{
    public class IndexModel : PageModel
    {
        private readonly ParcareContext _context;

        public IndexModel(ParcareContext context)
        {
            _context = context;
        }

        public IList<TipVehicul> TipVehicul { get; set; } = default!;

        public async Task OnGetAsync()
        {
            TipVehicul = await _context.TipVehicul.ToListAsync();
        }
    }
}