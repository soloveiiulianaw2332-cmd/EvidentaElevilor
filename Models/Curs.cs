using System.ComponentModel.DataAnnotations;

namespace EvidentaElevilor.Models
{
    public class Curs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Denumirea cursului este obligatorie.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Denumirea trebuie să conțină între 3 și 100 de caractere.")]
        [Display(Name = "Denumirea cursului")]
        public string Denumire { get; set; } = "";

        [Required(ErrorMessage = "Descrierea este obligatorie.")]
        [StringLength(500,
            ErrorMessage = "Descrierea nu poate depăși 500 de caractere.")]
        [Display(Name = "Descrierea cursului")]
        [DataType(DataType.MultilineText)]
        public string Descriere { get; set; } = "";

        [Required(ErrorMessage = "Numărul de ore este obligatoriu.")]
        [Range(1, 500,
            ErrorMessage = "Numărul de ore trebuie să fie între 1 și 500.")]
        [Display(Name = "Numărul de ore")]
        public int NumarOre { get; set; }

        public ICollection<ElevCurs> ElevCursuri { get; set; }
            = new List<ElevCurs>();
    }
}