using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("PORTFEL")]
    public class Portfel
    {
        [Key]
        public int ID_Portfela { get; set; } // [cite: 1098]

        [Required]
        [StringLength(100)]
        public string Nazwa_Portfela { get; set; } // [cite: 1099]

        public virtual ICollection<PozycjaPortfela> PozycjePortfela { get; set; }
    }
}