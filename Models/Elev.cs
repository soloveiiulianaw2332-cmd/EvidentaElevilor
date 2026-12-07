using System.ComponentModel.DataAnnotations;

namespace EvidentaElevilor.Models
{
    public class Elev
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Numele trebuie să conțină între 2 și 50 de caractere.")]
        [Display(Name = "Nume elev")]
        public string Nume { get; set; } = "";

        [Required(ErrorMessage = "Prenumele este obligatoriu.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Prenumele trebuie să conțină între 2 și 50 de caractere.")]
        [Display(Name = "Prenume elev")]
        public string Prenume { get; set; } = "";

        [Required(ErrorMessage = "Data nașterii este obligatorie.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data nașterii")]
        public DateTime DataNasterii { get; set; }

        [Required(ErrorMessage = "Adresa de e-mail este obligatorie.")]
        [EmailAddress(ErrorMessage = "Adresa de e-mail nu este validă.")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Adresa de e-mail")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Clasa este obligatorie.")]
        [StringLength(20)]
        [Display(Name = "Clasa elevului")]
        public string Clasa { get; set; } = "";

        [Required(ErrorMessage = "Telefonul este obligatoriu.")]
        [Phone(ErrorMessage = "Numărul de telefon nu este valid.")]
        [Display(Name = "Număr de telefon")]
        public string Telefon { get; set; } = "";

        public ICollection<ElevCurs> ElevCursuri { get; set; }
            = new List<ElevCurs>();
    }
}