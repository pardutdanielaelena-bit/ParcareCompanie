using System.ComponentModel.DataAnnotations;

namespace ParcareCompanie.Models
{
    public class TipVehicul
    {
        public int ID { get; set; }

     
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Denumirea trebuie să aibă între 3 și 50 caractere")]
        [Display(Name = "Tip Vehicul")]
        public string Denumire { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Descrierea nu poate depăși 200 caractere")]
        public string? Descriere { get; set; }

        public ICollection<LocParcare>? LocuriParcare { get; set; }
    }
}