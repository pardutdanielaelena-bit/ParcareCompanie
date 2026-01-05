using System.ComponentModel.DataAnnotations;

namespace ParcareCompanie.Models
{
    public class LocParcare
    {
        public int ID { get; set; }
        [Range(1, 100, ErrorMessage = "Numărul trebuie să fie între 1 și 100")]
        [Display(Name = "Număr Loc")]
        public int Numar { get; set; }

        [Display(Name = "Este Activ")]
        public bool EsteActiv { get; set; } = true;

        [Required(ErrorMessage = "Tipul vehiculului este obligatoriu")]
        [Display(Name = "Tip Vehicul")]
        public int? TipVehiculID { get; set; }
        public TipVehicul? TipVehicul { get; set; }

        public ICollection<Rezervare>? Rezervari { get; set; }
    }
}