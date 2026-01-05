using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ParcareCompanie.Data;
using ParcareCompanie.Models;
using System.ComponentModel.DataAnnotations;

namespace ParcareCompanie.Pages.Utilizatori
{
    public class CreateModel : PageModel
    {
        private readonly UserManager<Utilizator> _userManager;
        private readonly ParcareContext _context;

        public CreateModel(UserManager<Utilizator> userManager, ParcareContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public class InputModel
        {
            [Required(ErrorMessage = "Numele este obligatoriu")]
            public string Nume { get; set; } = string.Empty;

            [Required(ErrorMessage = "Prenumele este obligatoriu")]
            public string Prenume { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email-ul este obligatoriu")]
            [EmailAddress(ErrorMessage = "Email invalid")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Parola este obligatorie")]
            [DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola trebuie s? aib? minim 6 caractere")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Nr. înmatriculare este obligatoriu")]
            [Display(Name = "Nr. Înmatriculare")]
            public string NrInmatriculare { get; set; } = string.Empty;

            [Required(ErrorMessage = "Tipul vehiculului este obligatoriu")]
            [Display(Name = "Tip Vehicul")]
            public int TipVehiculID { get; set; }
        }

        public IActionResult OnGet()
        {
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

            var utilizator = new Utilizator
            {
                UserName = Input.Email,
                Email = Input.Email,
                Nume = Input.Nume,
                Prenume = Input.Prenume,
                NrInmatriculare = Input.NrInmatriculare,
                TipVehiculID = Input.TipVehiculID
            };

            var result = await _userManager.CreateAsync(utilizator, Input.Password);

            if (result.Succeeded)
            {
                return RedirectToPage("./Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewData["TipVehiculID"] = new SelectList(_context.TipVehicul, "ID", "Denumire");
            return Page();
        }
    }
}