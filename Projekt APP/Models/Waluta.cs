using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("WALUTA")]
    public class Waluta
    {
        [Key]
        public int ID_Waluty { get; set; } // [cite: 1068]

        [Required]
        [StringLength(3)]
        public string Kod_ISO { get; set; } // [cite: 1069]

        [Required]
        [StringLength(50)]
        public string Nazwa_Pelna { get; set; } // [cite: 1070]

        public virtual ICollection<Walor> Walory { get; set; }
    }
}