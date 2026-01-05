using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.Rezervari
{
    public class IndexModel : PageModel
    {
        private readonly ParcareContext _context;
        private readonly UserManager<Utilizator> _userManager;

        public IndexModel(ParcareContext context, UserManager<Utilizator> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Rezervare> Rezervari { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (User.IsInRole("Admin"))
            {

                // Adminul vede TOT (fără .Where pe ID)
                Rezervari = await _context.Rezervare
                    .Include(r => r.LocParcare)
                        .ThenInclude(l => l!.TipVehicul)
                    .Include(r => r.Utilizator) 
                    .OrderByDescending(r => r.DataRezervare)
                    .ToListAsync();
            }
            else
            {

                // Utilizatorul vede doar ce e al lui (păstrăm .Where)
                Rezervari = await _context.Rezervare
                    .Include(r => r.LocParcare)
                        .ThenInclude(l => l!.TipVehicul)
                    .Where(r => r.UtilizatorID == user.Id)
                    .OrderByDescending(r => r.DataRezervare)
                    .ToListAsync();
            }

            return Page();
        }
    }
}