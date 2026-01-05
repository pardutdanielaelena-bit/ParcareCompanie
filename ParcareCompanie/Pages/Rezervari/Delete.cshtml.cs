using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.Rezervari
{
    public class DeleteModel : PageModel
    {
        private readonly ParcareContext _context;
        private readonly UserManager<Utilizator> _userManager;

        public DeleteModel(ParcareContext context, UserManager<Utilizator> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Rezervare Rezervare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (id == null)
            {
                return NotFound();
            }

            var rezervare = await _context.Rezervare
                .Include(r => r.LocParcare)
                    .ThenInclude(l => l!.TipVehicul)
                .FirstOrDefaultAsync(m => m.ID == id && m.UtilizatorID == user.Id);

            if (rezervare == null)
            {
                return NotFound();
            }

            Rezervare = rezervare;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (id == null)
            {
                return NotFound();
            }

            var rezervare = await _context.Rezervare
                .FirstOrDefaultAsync(m => m.ID == id && m.UtilizatorID == user.Id);

            if (rezervare != null)
            {
                _context.Rezervare.Remove(rezervare);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}