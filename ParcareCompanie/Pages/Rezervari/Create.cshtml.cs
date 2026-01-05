using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Data;
using ParcareCompanie.Models;
using System.ComponentModel.DataAnnotations;

namespace ParcareCompanie.Pages.Rezervari
{
    public class CreateModel : PageModel
    {
        private readonly ParcareContext _context;
        private readonly UserManager<Utilizator> _userManager;

        public CreateModel(ParcareContext context, UserManager<Utilizator> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        [DataType(DataType.Date)]
        [Display(Name = "Data Rezervare")]
        public DateTime DataRezervare { get; set; } = DateTime.Today;

        [BindProperty]
        [Display(Name = "Loc Parcare")]
        public int? LocParcareID { get; set; }

        public string TipVehiculUtilizator { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadPageData(user, DataRezervare);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Dac? nu s-a selectat loc, doar reîncarc? pagina cu locurile pentru data selectat?
            if (LocParcareID == null)
            {
                await LoadPageData(user, DataRezervare);
                return Page();
            }

            // Verific? dac? locul e înc? disponibil
            var locOcupat = await _context.Rezervare
                .AnyAsync(r => r.LocParcareID == LocParcareID && r.DataRezervare == DataRezervare);

            if (locOcupat)
            {
                ModelState.AddModelError(string.Empty, "Acest loc a fost rezervat între timp. Selecteaz? alt loc.");
                await LoadPageData(user, DataRezervare);
                return Page();
            }

            // Creeaz? rezervarea
            var rezervare = new Rezervare
            {
                UtilizatorID = user.Id,
                LocParcareID = LocParcareID,
                DataRezervare = DataRezervare
            };

            _context.Rezervare.Add(rezervare);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task LoadPageData(Utilizator user, DateTime data)
        {
            // Ob?ine tipul de vehicul al utilizatorului
            var tipVehicul = await _context.TipVehicul.FindAsync(user.TipVehiculID);
            TipVehiculUtilizator = tipVehicul?.Denumire ?? "Necunoscut";

            // Ob?ine locurile rezervate pentru data selectat?
            var locuriRezervate = await _context.Rezervare
                .Where(r => r.DataRezervare == data)
                .Select(r => r.LocParcareID)
                .ToListAsync();

            // Ob?ine locurile disponibile pentru tipul de vehicul al utilizatorului
            var locuriDisponibile = await _context.LocParcare
                .Where(l => l.TipVehiculID == user.TipVehiculID
                         && l.EsteActiv
                         && !locuriRezervate.Contains(l.ID))
                .OrderBy(l => l.Numar)
                .ToListAsync();

            ViewData["LocuriDisponibile"] = new SelectList(locuriDisponibile, "ID", "Numar");
        }
    }
}