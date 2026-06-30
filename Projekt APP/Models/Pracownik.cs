using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("PRACOWNIK")]
    public class Pracownik
    {
        [Key]
        public int ID_Pracownika { get; set; } // [cite: 1082]

        [Required]
        [StringLength(50)]
        public string Login { get; set; } // [cite: 1083]

        [Required]
        [StringLength(255)]
        public string Haslo { get; set; } // [cite: 1084]

        public virtual ICollection<Notowanie> Notowania { get; set; }
    }
}