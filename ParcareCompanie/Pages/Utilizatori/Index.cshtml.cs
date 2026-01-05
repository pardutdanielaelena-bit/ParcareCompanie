using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

namespace ParcareCompanie.Pages.Utilizatori
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<Utilizator> _userManager;
        private readonly ParcareContext _context;

        public IndexModel(UserManager<Utilizator> userManager, ParcareContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IList<Utilizator> Utilizatori { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var users = _userManager.Users.ToList();

            foreach (var user in users)
            {
                if (user.TipVehiculID != null)
                {
                    user.TipVehicul = await _context.TipVehicul.FindAsync(user.TipVehiculID);
                }
            }

            Utilizatori = users;
        }
    }
}