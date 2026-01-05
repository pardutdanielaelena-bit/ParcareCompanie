using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ParcareCompanie.Models
{
    public class Utilizator : IdentityUser
    {
        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Numele trebuie să aibă între 2 și 50 caractere")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prenumele este obligatoriu")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Prenumele trebuie să aibă între 2 și 50 caractere")]
        public string Prenume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nr. înmatriculare este obligatoriu")]
        [RegularExpression(@"^(B|[A-Z]{2})[0-9]{2,3}[A-Z]{3}$",
            ErrorMessage = "Format invalid. Ex: B100ABC sau CJ01XYZ")]
        [Display(Name = "Nr. Înmatriculare")]
        public string NrInmatriculare { get; set; } = string.Empty;

        public int? TipVehiculID { get; set; }
        public TipVehicul? TipVehicul { get; set; }

        public ICollection<Rezervare>? Rezervari { get; set; }
    }
}