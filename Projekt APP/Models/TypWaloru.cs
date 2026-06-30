using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("TYP_WALORU")]
    public class TypWaloru
    {
        [Key]
        public int ID_Typu { get; set; } // [cite: 1078]

        [Required]
        [StringLength(50)]
        public string Nazwa_Typu { get; set; } // [cite: 1079]

        public virtual ICollection<Walor> Walory { get; set; }
    }
}