using System.ComponentModel.DataAnnotations;

namespace ParcareCompanie.Models
{
    public class Rezervare
    {
        public int ID { get; set; }

        public string? UtilizatorID { get; set; }
        public Utilizator? Utilizator { get; set; }

        [Display(Name = "Loc Parcare")]
        public int? LocParcareID { get; set; }
        public LocParcare? LocParcare { get; set; }

        [Required(ErrorMessage = "Data rezervării este obligatorie")]
        [DataType(DataType.Date)]
        [Display(Name = "Data Rezervare")]
        public DateTime DataRezervare { get; set; }
    }
}