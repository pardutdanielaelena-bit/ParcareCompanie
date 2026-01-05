using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.LocuriParcare
{
    public class IndexModel : PageModel
    {
        private readonly ParcareContext _context;

        public IndexModel(ParcareContext context)
        {
            _context = context;
        }

        public IList<LocParcare> LocParcare { get; set; } = default!;

        public async Task OnGetAsync()
        {
            LocParcare = await _context.LocParcare
                .Include(l => l.TipVehicul)
                .ToListAsync();
        }
    }
}