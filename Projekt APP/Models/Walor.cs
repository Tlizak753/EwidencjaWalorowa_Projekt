using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("WALOR")]
    public class Walor
    {
        [Key]
        public int ID_Waloru { get; set; } // [cite: 1087]

        [Required]
        [StringLength(10)]
        public string Ticker { get; set; } // [cite: 1088]

        [Required]
        [StringLength(200)]
        public string Nazwa_Pelna { get; set; } // [cite: 1089]

        public int ID_Gieldy { get; set; } // [cite: 1090]
        public int ID_Typu { get; set; } // [cite: 1091]
        public int ID_Waluty_Notowania { get; set; } // [cite: 1092]

        [ForeignKey("ID_Gieldy")]
        public virtual Gielda Gielda { get; set; } // [cite: 1093]

        [ForeignKey("ID_Typu")]
        public virtual TypWaloru TypWaloru { get; set; } // [cite: 1094]

        [ForeignKey("ID_Waluty_Notowania")]
        public virtual Waluta Waluta { get; set; } // [cite: 1095]

        public virtual ICollection<Notowanie> Notowania { get; set; }
        public virtual ICollection<PozycjaPortfela> PozycjePortfela { get; set; }
    }
}